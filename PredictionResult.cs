namespace YMH219_ImageClassifier
{
    public class CategoryScore
    {
        public string Category { get; set; } = string.Empty;
        public float Score { get; set; }
        public string FormattedScore => $"%{Score * 100:F2}";
    }

    public class PredictionResult
    {
        public string ImageFileName { get; set; } = string.Empty;
        public string ImageFullPath { get; set; } = string.Empty;
        public string PredictedLabel { get; set; } = string.Empty;
        public float TopConfidence { get; set; }
        public string FormattedTopConfidence => $"%{TopConfidence * 100:F2}";
        public List<CategoryScore> AllScores { get; set; } = new List<CategoryScore>();
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}