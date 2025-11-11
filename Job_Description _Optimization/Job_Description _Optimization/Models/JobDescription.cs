using System.ComponentModel.DataAnnotations;

namespace Job_Description_Optimization.Models
{
    public class JobDescription
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string? Department { get; set; }
        public string? Location { get; set; }
        public string? EmploymentType { get; set; }
        public string? ExperienceLevel { get; set; }
        public string? WorkType { get; set; }
        public string? Industry { get; set; }

        public int? LocationRadius { get; set; }
        public string? Status { get; set; } // draft, posted

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? PostedAt { get; set; }

        public int? AnalysisScore { get; set; }

        // Navigation
        public virtual User User { get; set; }
        public virtual ICollection<AnalysisResult> AnalysisResults { get; set; }
    }
}