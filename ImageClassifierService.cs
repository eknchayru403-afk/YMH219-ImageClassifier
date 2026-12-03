using Microsoft.ML;
using Microsoft.ML.Data;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Eğitilmiş ML.NET modelini yükleyen, tekli ve klasör bazlı toplu görüntü sınıflandırması yapan servis sınıfı.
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
        /// Eğitilmiş .zip model dosyasını diske erişip belleğe yükler.
        /// </summary>
        public void LoadModel(string modelPath)
        {
            if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
                throw new FileNotFoundException("Belirtilen model dosyası (.zip) bulunamadı.", modelPath);

            UnloadModel();

            _trainedModel = _mlContext.Model.Load(modelPath, out DataViewSchema modelSchema);
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageInput, ImagePrediction>(_trainedModel);
            LoadedModelPath = modelPath;

            _categoryLabels = ExtractCategoryLabels();
        }

        /// <summary>
        /// Mevcut modeli bellekten ve dosya kilidinden serbest bırakır.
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
        /// Modelin çıkış şemasındaki Score sütunundan kategori isimlerini (SlotNames) okur.
        /// </summary>
        private string[] ExtractCategoryLabels()
        {
            if (_predictionEngine == null)
                return Array.Empty<string>();

            var scoreColumn = _predictionEngine.OutputSchema.GetColumnOrNull("Score");
            if (scoreColumn.HasValue && scoreColumn.Value.HasSlotNames())
            {
                VBuffer<ReadOnlyMemory<char>> slotNames = default;
                scoreColumn.Value.GetSlotNames(ref slotNames);
                return slotNames.DenseValues().Select(s => s.ToString()).ToArray();
            }

            return Array.Empty<string>();
        }

        /// <summary>
        /// Tek bir görüntü dosyası için kategori tahmini ve tüm sınıfların güven skorlarını döndürür.
        /// </summary>
        public PredictionResult PredictSingle(string imagePath)
        {
            if (_predictionEngine == null)
                throw new InvalidOperationException("Tahmin yapmadan önce bir ML.NET modeli yüklemeli veya eğitmelisiniz.");

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                throw new FileNotFoundException("Seçilen görüntü dosyası bulunamadı.", imagePath);

            string ext = Path.GetExtension(imagePath).ToLowerInvariant();
            if (!SupportedExtensions.Contains(ext))
                throw new NotSupportedException($"Desteklenmeyen dosya uzantısı ({ext}). Lütfen .jpg, .jpeg, .png veya .bmp seçin.");

            var fileInfo = new FileInfo(imagePath);
            if (fileInfo.Length == 0)
                throw new InvalidDataException("Seçilen görüntü dosyası boş (0 bayt) veya bozuk.");

            var input = new ImageInput { ImagePath = imagePath };
            ImagePrediction prediction = _predictionEngine.Predict(input);

            var allScores = new List<CategoryScore>();
            float[] scores = prediction.Score ?? Array.Empty<float>();

            for (int i = 0; i < scores.Length; i++)
            {
                string label = i < _categoryLabels.Length ? _categoryLabels[i] : $"Kategori_{i + 1}";
                allScores.Add(new CategoryScore
                {
                    Category = label,
                    Score = scores[i]
                });
            }

            allScores = allScores.OrderByDescending(s => s.Score).ToList();
            float topConfidence = allScores.Count > 0 ? allScores[0].Score : 0f;

            return new PredictionResult
            {
                ImageFileName = Path.GetFileName(imagePath),
                ImageFullPath = imagePath,
                PredictedLabel = string.IsNullOrWhiteSpace(prediction.PredictedLabel) ? "Bilinmiyor" : prediction.PredictedLabel,
                TopConfidence = topConfidence,
                AllScores = allScores,
                Timestamp = DateTime.Now
            };
        }

        /// <summary>
        /// Seçilen klasör ve tüm alt klasörlerindeki desteklenen görüntüleri toplu olarak sınıflandırır.
        /// </summary>
        public List<PredictionResult> PredictBatch(string folderPath)
        {
            if (_predictionEngine == null)
                throw new InvalidOperationException("Toplu tahmin için önce bir model yüklemeli veya eğitmelisiniz.");

            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                throw new DirectoryNotFoundException("Seçilen klasör bulunamadı.");

            var imageFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                .Where(f => SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .ToList();

            if (imageFiles.Count == 0)
                throw new InvalidOperationException("Seçilen klasör ve alt klasörlerinde desteklenen formatta (.jpg, .png, .bmp) görüntü bulunamadı.");

            var results = new List<PredictionResult>();
            foreach (var file in imageFiles)
            {
                try
                {
                    results.Add(PredictSingle(file));
                }
                catch
                {
                    // Bozuk veya okunamayan tekil dosyaları atlayıp diğer görsellerle devam ediyoruz
                }
            }

            return results;
        }

        /// <summary>
        /// Tahmin sonuçlarını okunabilir bir metin (.txt) raporu olarak dışa aktarır.
        /// </summary>
        public void ExportResultsToFile(IEnumerable<PredictionResult> results, string outputFilePath)
        {
            var resultList = results.ToList();
            if (resultList.Count == 0)
                throw new InvalidOperationException("Kaydedilecek tahmin sonucu bulunamadı.");

            var lines = new List<string>
            {
                "=================================================================",
                "YMH 219 - ML.NET GÖRÜNTÜ SINIFLANDIRMA TAHMİN RAPORU",
                $"Oluşturulma Tarihi : {DateTime.Now:dd.MM.yyyy HH:mm:ss}",
                $"Kullanılan Model   : {Path.GetFileName(LoadedModelPath)}",
                $"Toplam Tahmin      : {resultList.Count}",
                "=================================================================",
                ""
            };

            foreach (var item in resultList)
            {
                lines.Add($"[{item.Timestamp:HH:mm:ss}] Dosya: {item.ImageFileName} -> Tahmin: {item.PredictedLabel} (Güven: {item.FormattedTopConfidence})");
                if (item.AllScores.Count > 0)
                {
                    string detail = string.Join(" | ", item.AllScores.Select(s => $"{s.Category}: {s.FormattedScore}"));
                    lines.Add($"           Detay Skorlar: {detail}");
                }
                lines.Add("-----------------------------------------------------------------");
            }

            File.WriteAllLines(outputFilePath, lines);
        }

        public void Dispose()
        {
            UnloadModel();
        }
    }
}