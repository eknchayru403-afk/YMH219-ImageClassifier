using Microsoft.ML;
using Microsoft.ML.Data;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Eğitilmiş ML.NET modelini yükleyen, hata kontrollerini yapan ve tekli/toplu görüntü tahmini üreten servis sınıfı.
    /// </summary>
    public class ImageClassifierService : IDisposable
    {
        private readonly MLContext _mlContext;
        private ITransformer? _trainedModel;
        private PredictionEngine<ImageInput, ImagePrediction>? _predictionEngine;
        private string[] _categoryLabels = Array.Empty<string>();

        private static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };

        public bool IsModelLoaded => _predictionEngine != null;
        public string LoadedModelPath { get; private set; } = string.Empty;

        public ImageClassifierService()
        {
            _mlContext = new MLContext(seed: 1);
        }

        /// <summary>
        /// Diskteki eğitilmiş .zip model dosyasını yükler ve tahmin motorunu hazırlar.
        /// </summary>
        public void LoadModel(string modelPath)
        {
            if (string.IsNullOrWhiteSpace(modelPath))
                throw new ArgumentException("Model dosya yolu boş olamaz.");

            if (!File.Exists(modelPath))
                throw new FileNotFoundException($"Eğitilmiş model dosyası bulunamadı: {modelPath}");

            // Önceki motor varsa belleği temizliyoruz
            _predictionEngine?.Dispose();

            _trainedModel = _mlContext.Model.Load(modelPath, out DataViewSchema modelSchema);
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageInput, ImagePrediction>(_trainedModel);
            LoadedModelPath = modelPath;

            // Modelin eğitim sırasındaki kategori etiketlerini (SlotNames) şemadan çekiyoruz
            ExtractCategoryLabels();
        }

        /// <summary>
        /// Yeni model eğitimi veya dosya değişimi öncesinde mevcut modeli bellekten ve dosya kilidinden serbest bırakır.
        /// </summary>
        public void UnloadModel()
        {
            _predictionEngine?.Dispose();
            _predictionEngine = null;
            _trainedModel = null;
            _categoryLabels = Array.Empty<string>();
            LoadedModelPath = string.Empty;
        }

        /// <summary>
        /// Modelin çıkış şemasından kategori isimlerini sırasıyla alır.
        /// </summary>
        private void ExtractCategoryLabels()
        {
            if (_predictionEngine == null) return;

            var scoreColumn = _predictionEngine.OutputSchema.GetColumnOrNull("Score");
            if (scoreColumn.HasValue && scoreColumn.Value.HasSlotNames())
            {
                VBuffer<ReadOnlyMemory<char>> slotNames = default;
                scoreColumn.Value.GetSlotNames(ref slotNames);
                _categoryLabels = slotNames.DenseValues().Select(s => s.ToString()).ToArray();
            }
        }

        /// <summary>
        /// Verilen tek bir görüntü dosyası için kategori ve tüm sınıfların güven skorlarını tahmin eder.
        /// </summary>
        public PredictionResult PredictSingle(string imagePath)
        {
            if (!IsModelLoaded || _predictionEngine == null)
                throw new InvalidOperationException("Tahmin yapabilmek için önce bir model yüklemeli veya eğitmelisiniz.");

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                throw new FileNotFoundException("Seçilen görüntü dosyası diskte bulunamadı.");

            string ext = Path.GetExtension(imagePath).ToLowerInvariant();
            if (!SupportedExtensions.Contains(ext))
                throw new NotSupportedException($"Desteklenmeyen dosya formatı ({ext}). Lütfen .jpg, .jpeg, .png veya .bmp seçin.");

            byte[] imageBytes = File.ReadAllBytes(imagePath);
            if (imageBytes.Length == 0)
                throw new InvalidDataException("Seçilen görüntü dosyası boş veya bozuk.");

            var input = new ImageInput
            {
                ImagePath = imagePath,
                Image = imageBytes
            };

            ImagePrediction rawPrediction = _predictionEngine.Predict(input);

            var allScores = new List<CategoryScore>();
            for (int i = 0; i < rawPrediction.Score.Length; i++)
            {
                string labelName = (i < _categoryLabels.Length)
                    ? _categoryLabels[i]
                    : $"Kategori_{i + 1}";

                allScores.Add(new CategoryScore
                {
                    Category = labelName,
                    Probability = rawPrediction.Score[i]
                });
            }

            // En yüksek güven skorundan en düşüğe doğru sıralıyoruz
            allScores = allScores.OrderByDescending(s => s.Probability).ToList();

            float topScore = allScores.Count > 0 ? allScores[0].Probability : 0f;

            return new PredictionResult
            {
                ImageFileName = Path.GetFileName(imagePath),
                PredictedLabel = rawPrediction.PredictedLabel,
                TopConfidence = topScore,
                AllScores = allScores
            };
        }

        /// <summary>
        /// İsteğe Bağlı Geliştirme: Seçilen klasördeki tüm geçerli görüntüleri toplu olarak tahmin eder.
        /// </summary>
        public List<PredictionResult> PredictBatch(string folderPath)
        {
            if (!IsModelLoaded)
                throw new InvalidOperationException("Toplu tahmin için önce bir model yüklemelisiniz.");

            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                throw new DirectoryNotFoundException("Seçilen klasör bulunamadı.");

            var imageFiles = Directory.GetFiles(folderPath)
                .Where(f => SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .ToList();

            if (imageFiles.Count == 0)
                throw new FileNotFoundException("Seçilen klasörde desteklenen formatta (.jpg, .png, .bmp) görüntü bulunamadı.");

            var results = new List<PredictionResult>();
            foreach (var file in imageFiles)
            {
                results.Add(PredictSingle(file));
            }

            return results;
        }

        /// <summary>
        /// İsteğe Bağlı Geliştirme: Tahmin sonuçlarını metin dosyasına kaydeder.
        /// </summary>
        public void ExportResultsToFile(IEnumerable<PredictionResult> results, string saveFilePath)
        {
            var lines = new List<string>
            {
                "YMH 219 - ML.NET Görüntü Sınıflandırma Tahmin Raporu",
                $"Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}",
                new string('-', 60)
            };

            foreach (var item in results)
            {
                string detailScores = string.Join(", ", item.AllScores.Select(s => $"{s.Category}: {s.FormattedScore}"));
                lines.Add($"Dosya: {item.ImageFileName} | Tahmin: {item.PredictedLabel} ({item.FormattedTopConfidence}) | Detay: [{detailScores}]");
            }

            File.WriteAllLines(saveFilePath, lines);
        }

        public void Dispose()
        {
            _predictionEngine?.Dispose();
        }
    }
}