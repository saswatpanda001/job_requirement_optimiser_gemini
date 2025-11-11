// Add to Models folder - PersonaMatchResult.cs
using System.Text.Json;

namespace Job_Description_Optimization.Models
{
    public class PersonaMatchResult
    {
        public int Id { get; set; }
        public int JobDescriptionId { get; set; }
        public int CandidatePersonaId { get; set; }

        public decimal OverallMatchScore { get; set; } // 0-100
        public decimal SkillsMatchScore { get; set; }
        public decimal CompensationMatchScore { get; set; }
        public decimal WorkStyleMatchScore { get; set; }
        public decimal CultureMatchScore { get; set; }

        public string StrengthsJson { get; set; }
        public string GapsJson { get; set; }
        public string RecommendationsJson { get; set; }

        public int PredictedApplicationProbability { get; set; } // 0-100%
        public string FitLevel { get; set; } // "Perfect", "Good", "Average", "Poor"

        public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual JobDescription JobDescription { get; set; }
       
        // Helper methods
        public List<string> Strengths => string.IsNullOrEmpty(StrengthsJson)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(StrengthsJson);

        public List<string> Gaps => string.IsNullOrEmpty(GapsJson)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(GapsJson);

        public List<string> Recommendations => string.IsNullOrEmpty(RecommendationsJson)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(RecommendationsJson);
    }
}