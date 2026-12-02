using Microsoft.ML.Data;

namespace YMH219_ImageClassifier
{
    /// <summary>
    /// ML.NET eğitim ve tahmin pipeline'ına verilen ham görüntü verisi modeli.
    /// </summary>
    public class ImageInput
    {
        public byte[] Image { get; set; } = Array.Empty<byte>();
        public string Label { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
    }

    /// <summary>
    /// ML.NET modelinin tahmin çıktısını karşılayan sınıf.
    /// </summary>
    public class ImagePrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; } = string.Empty;

        [ColumnName("Score")]
        public float[] Score { get; set; } = Array.Empty<float>();
    }
}