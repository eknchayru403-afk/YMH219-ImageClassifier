using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Verilen klasördeki etiketli görüntülerle ML.NET görüntü sınıflandırma modelini eğiten servis.
    /// </summary>
    public class ModelTrainerService
    {
        private readonly MLContext _mlContext;

        public ModelTrainerService()
        {
            // Sabit seed değeri vererek tekrarlanabilir eğitim sonuçları elde ediyoruz
            _mlContext = new MLContext(seed: 1);
        }

        /// <summary>
        /// Belirtilen veri seti klasöründen modeli eğitir ve hedef dosya yoluna kaydeder.
        /// </summary>
        /// <param name="datasetFolderPath">Alt klasörleri kategori adı olan ana veri seti klasörü</param>
        /// <param name="modelSavePath">Eğitilen modelin kaydedileceği .zip dosya yolu</param>
        /// <returns>Eğitim doğruluk oranı ve kategori sayısını içeren özet bilgi</returns>
        public (double MicroAccuracy, int CategoryCount, int TotalImages) TrainAndSaveModel(
            string datasetFolderPath,
            string modelSavePath)
        {
            if (string.IsNullOrWhiteSpace(datasetFolderPath) || !Directory.Exists(datasetFolderPath))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı.");

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            var categoryDirs = Directory.GetDirectories(datasetFolderPath);

            if (categoryDirs.Length < 2)
                throw new InvalidOperationException("Eğitim için en az 2 farklı kategori klasörü bulunmalıdır.");

            // Klasörlerdeki görüntü yollarını ve klasör adından etiketlerini topluyoruz
            var imageList = new List<ImageInput>();
            foreach (var dir in categoryDirs)
            {
                string label = new DirectoryInfo(dir).Name;
                var files = Directory.GetFiles(dir)
                    .Where(f => allowedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()));

                foreach (var file in files)
                {
                    imageList.Add(new ImageInput
                    {
                        ImagePath = file,
                        Label = label,
                        Image = File.ReadAllBytes(file)
                    });
                }
            }

            if (imageList.Count < 4)
                throw new InvalidOperationException("Eğitim için yeterli sayıda geçerli görüntü (.jpg/.png) bulunamadı.");

            // Veriyi ML.NET IDataView yapısına yükleyip karıştırıyoruz
            IDataView fullData = _mlContext.Data.LoadFromEnumerable(imageList);
            IDataView shuffledData = _mlContext.Data.ShuffleRows(fullData, seed: 1);

            // Veriyi %80 Eğitim (Train) ve %20 Doğrulama (Test) olarak bölüyoruz
            var trainTestSplit = _mlContext.Data.TrainTestSplit(shuffledData, testFraction: 0.2, seed: 1);

            // Ön işleme: Metin etiketlerini sayısal anahtara (Key) çeviriyoruz
            var preprocessingPipeline = _mlContext.Transforms.Conversion.MapValueToKey(
                outputColumnName: "LabelAsKey",
                inputColumnName: nameof(ImageInput.Label));

            // ResNetV250 mimarisi ile görüntü sınıflandırma seçenekleri
            var classifierOptions = new ImageClassificationTrainer.Options()
            {
                FeatureColumnName = nameof(ImageInput.Image),
                LabelColumnName = "LabelAsKey",
                ValidationSet = trainTestSplit.TestSet,
                Arch = ImageClassificationTrainer.Architecture.ResnetV250,
                Epoch = 20,
                BatchSize = 10,
                LearningRate = 0.01f,
                ReuseTrainSetBottleneckCachedValues = true,
                ReuseValidationSetBottleneckCachedValues = true
            };

            // Eğitim pipeline'ı: Ön işleme -> Derin Öğrenme Sınıflandırıcı -> Tahmini tekrar metin etiketine çevirme
            var trainingPipeline = preprocessingPipeline
                .Append(_mlContext.MulticlassClassification.Trainers.ImageClassification(classifierOptions))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: "PredictedLabel",
                    inputColumnName: "PredictedLabel"));

            // Modeli eğitiyoruz
            ITransformer trainedModel = trainingPipeline.Fit(trainTestSplit.TrainSet);

            // Doğrulama seti üzerinde modelin başarımını ölçüyoruz
            IDataView predictions = trainedModel.Transform(trainTestSplit.TestSet);
            var metrics = _mlContext.MulticlassClassification.Evaluate(
                predictions,
                labelColumnName: "LabelAsKey",
                predictedLabelColumnName: "PredictedLabel");

            // Eğitilen modeli diske kaydediyoruz
            string? modelDir = Path.GetDirectoryName(modelSavePath);
            if (!string.IsNullOrEmpty(modelDir) && !Directory.Exists(modelDir))
                Directory.CreateDirectory(modelDir);

            _mlContext.Model.Save(trainedModel, trainTestSplit.TrainSet.Schema, modelSavePath);

            return (metrics.MicroAccuracy, categoryDirs.Length, imageList.Count);
        }
    }
}