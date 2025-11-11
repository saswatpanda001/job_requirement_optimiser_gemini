namespace Job_Description_Optimization.Models
{
    public class AnalysisResult
    {
        public int Id { get; set; }
        public int JobDescriptionId { get; set; }

        public int OverallScore { get; set; }
        public int MatchabilityScore { get; set; }

        public string? Categories { get; set; } // JSON
        public string? Suggestions { get; set; } // JSON
        public string? MatchabilityHints { get; set; } // JSON

        public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual JobDescription? JobDescription { get; set; }
    }
}