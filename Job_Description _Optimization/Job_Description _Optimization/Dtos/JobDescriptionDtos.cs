using System.ComponentModel.DataAnnotations;

namespace Job_Description_Optimization.DTOs
{
    public class JobDescriptionAnalyzeDto
    {
        [Required]
        public string Content { get; set; }
        public string? Title { get; set; }
    }

    public class BuilderDto
    {
        [Required]
        public string JobTitle { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public string WorkType { get; set; }

        [Required]
        public string EmploymentType { get; set; }

        [Required]
        public string Industry { get; set; }

        public string Responsibilities { get; set; }
        public string Skills { get; set; }
        public string SalaryRange { get; set; }
        public string AdditionalNotes { get; set; }
    }

    public class ApplySuggestionsDto
    {
        [Required]
        public List<int> SuggestionIds { get; set; }
    }

    public class PostJobDto
    {
        [Required]
        public int LocationRadius { get; set; }

        [Required]
        public string Status { get; set; }
    }

    public class AnalysisResultDto
    {
        public int Id { get; set; }
        public int OverallScore { get; set; }
        public int MatchabilityScore { get; set; }
        public List<CategoryDto> Categories { get; set; }
        public MatchabilityHintsDto MatchabilityHints { get; set; }
    }

    public class CategoryDto
    {
        public string Name { get; set; }
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public string Priority { get; set; }
        public List<IssueDto> Issues { get; set; }
    }

    public class IssueDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string Severity { get; set; }
        public string Suggestion { get; set; }
        public string Original { get; set; }
        public string Suggested { get; set; }
        public bool? Accepted { get; set; }
    }

    public class MatchabilityHintsDto
    {
        public int KeyFieldsCoverage { get; set; }
        public List<string> MissingKeywords { get; set; }
        public string ReadinessLevel { get; set; }
        public List<string> Suggestions { get; set; }
    }
}