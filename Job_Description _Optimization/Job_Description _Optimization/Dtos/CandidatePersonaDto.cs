// Add to DTOs folder
namespace Job_Description_Optimization.DTOs
{
    public class CandidatePersonaDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string ExperienceLevel { get; set; }
        public string Description { get; set; }
        public List<string> TechnicalSkills { get; set; } = new();
        public List<string> SoftSkills { get; set; } = new();
        public List<string> Motivators { get; set; } = new();
        public List<string> Education { get; set; } = new();
        public string LocationPreference { get; set; }
        public string WorkArrangement { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public List<string> IndustryPreferences { get; set; } = new();
        public string CompanySizePreference { get; set; }
    }

    public class PersonaMatchRequestDto
    {
        public int JobDescriptionId { get; set; }
        public int? PersonaId { get; set; }
        public string? PersonaName { get; set; } // For quick matching without saving persona
    }

    public class PersonaMatchResultDto
    {
        public int PersonaMatchId { get; set; }
        public CandidatePersonaDto Persona { get; set; }
        public decimal OverallMatchScore { get; set; }
        public decimal SkillsMatchScore { get; set; }
        public decimal CompensationMatchScore { get; set; }
        public decimal WorkStyleMatchScore { get; set; }
        public decimal CultureMatchScore { get; set; }
        public List<string> Strengths { get; set; } = new();
        public List<string> Gaps { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
        public int PredictedApplicationProbability { get; set; }
        public string FitLevel { get; set; }
        public List<MatchBreakdownDto> Breakdown { get; set; } = new();
    }

    public class MatchBreakdownDto
    {
        public string Category { get; set; }
        public decimal Score { get; set; }
        public string Feedback { get; set; }
        public List<string> MatchedItems { get; set; } = new();
        public List<string> MissingItems { get; set; } = new();
    }

    public class PersonaComparisonResultDto
    {
        public int JobDescriptionId { get; set; }
        public List<PersonaMatchResultDto> PersonaMatches { get; set; } = new();
        public string BestFitPersona { get; set; }
        public decimal BestFitScore { get; set; }
    }
}



