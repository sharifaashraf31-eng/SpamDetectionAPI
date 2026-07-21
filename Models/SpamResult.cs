namespace SpamDetectionAPI.Models
{
    public class SpamResult
    {
        public int SpamScore { get; set; }

        public int SpamProbability { get; set; }

        public string Classification { get; set; } = string.Empty;

        public int ConfidenceScore { get; set; }

        public string Recommendation { get; set; } = string.Empty;

        public List<string> Reasons { get; set; } = new();
        public int AiConfidence { get; set; }
    }
}