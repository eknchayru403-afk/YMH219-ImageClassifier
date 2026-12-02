namespace YMH219_ImageClassifier
{
    /// <summary>
    /// Tek bir kategoriye ait isim ve yüzdelik güven skoru bilgisi.
    /// </summary>
    public class CategoryScore
    {
        public string Category { get; set; } = string.Empty;
        public float Probability { get; set; }
        public string FormattedScore => $"%{Probability * 100:F2}";
    }

    /// <summary>
    /// Görüntü sınıflandırma işleminin arayüze sunulan kapsüllenmiş sonucu.
    /// </summary>
    public class PredictionResult
    {
        public string ImageFileName { get; set; } = string.Empty;
        public string PredictedLabel { get; set; } = string.Empty;
        public float TopConfidence { get; set; }
        public List<CategoryScore> AllScores { get; set; } = new List<CategoryScore>();

        public string FormattedTopConfidence => $"%{TopConfidence * 100:F2}";
    }
}