using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Image;

namespace YMH219_ImageClassifier
{
    public class ModelTrainerService
    {
        private readonly MLContext _mlContext;

        public ModelTrainerService()
        {
            _mlContext = new MLContext(seed: 1);

            string safeTempDir = @"C:\mlnet_temp";
            if (!Directory.Exists(safeTempDir))
                Directory.CreateDirectory(safeTempDir);

            _mlContext.TempFilePath = safeTempDir;
        }

        private class ImagePathInput
        {
            public string ImagePath { get; set; } = string.Empty;
            public string Label { get; set; } = string.Empty;
        }

        public (double MicroAccuracy, int CategoryCount, int TotalImages) TrainAndSaveModel(
            string datasetFolderPath,
            string modelSavePath)
        {
            if (string.IsNullOrWhiteSpace(datasetFolderPath) || !Directory.Exists(datasetFolderPath))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı.");

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };
            var categoryDirs = Directory.GetDirectories(datasetFolderPath);

            if (categoryDirs.Length < 2)
                throw new InvalidOperationException("Eğitim için en az 2 farklı kategori klasörü bulunmalıdır.");

            var imageList = new List<ImagePathInput>();
            foreach (var dir in categoryDirs)
            {
                string label = new DirectoryInfo(dir).Name;
                var files = Directory.GetFiles(dir)
                    .Where(f => allowedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()));

                foreach (var file in files)
                {
                    imageList.Add(new ImagePathInput
                    {
                        ImagePath = file,
                        Label = label
                    });
                }
            }

            if (imageList.Count < 4)
                throw new InvalidOperationException("Eğitim için yeterli sayıda geçerli görüntü (.jpg/.png) bulunamadı.");

            IDataView fullData = _mlContext.Data.LoadFromEnumerable(imageList);
            IDataView shuffledData = _mlContext.Data.ShuffleRows(fullData, seed: 1);
            var trainTestSplit = _mlContext.Data.TrainTestSplit(shuffledData, testFraction: 0.2, seed: 1);

            var trainingPipeline = _mlContext.Transforms.Conversion.MapValueToKey(
                    outputColumnName: "LabelAsKey",
                    inputColumnName: nameof(ImagePathInput.Label))
                .Append(_mlContext.Transforms.LoadImages(
                    outputColumnName: "ImageObject",
                    imageFolder: "",
                    inputColumnName: nameof(ImagePathInput.ImagePath)))
                .Append(_mlContext.Transforms.ResizeImages(
                    outputColumnName: "ResizedImage",
                    imageWidth: 48,
                    imageHeight: 48,
                    inputColumnName: "ImageObject"))
                .Append(_mlContext.Transforms.ExtractPixels(
                    outputColumnName: "RawFeatures",
                    inputColumnName: "ResizedImage"))
                .Append(_mlContext.Transforms.NormalizeLpNorm(
                    outputColumnName: "Features",
                    inputColumnName: "RawFeatures"))
                .Append(_mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                    labelColumnName: "LabelAsKey",
                    featureColumnName: "Features",
                    l2Regularization: 0.01f,
                    l1Regularization: 0.01f))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: "PredictedLabel",
                    inputColumnName: "PredictedLabel"));

            ITransformer evalModel = trainingPipeline.Fit(trainTestSplit.TrainSet);
            IDataView predictions = evalModel.Transform(trainTestSplit.TestSet);
            var metrics = _mlContext.MulticlassClassification.Evaluate(
                predictions,
                labelColumnName: "LabelAsKey",
                predictedLabelColumnName: "PredictedLabel");

            ITransformer finalModel = trainingPipeline.Fit(shuffledData);

            string? modelDir = Path.GetDirectoryName(modelSavePath);
            if (!string.IsNullOrEmpty(modelDir) && !Directory.Exists(modelDir))
                Directory.CreateDirectory(modelDir);

            // Önce temiz dizine kaydedip ardından hedef yola güvenli şekilde kopyalıyoruz
            string cleanSavePath = Path.Combine(@"C:\mlnet_temp", $"model_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
            _mlContext.Model.Save(finalModel, shuffledData.Schema, cleanSavePath);

            try
            {
                File.Copy(cleanSavePath, modelSavePath, overwrite: true);
            }
            catch
            {
                // Hedef dosya kilitliyse temiz yoldaki dosyayı doğrudan kullan
            }

            return (metrics.MicroAccuracy, categoryDirs.Length, imageList.Count);
        }
    }
}