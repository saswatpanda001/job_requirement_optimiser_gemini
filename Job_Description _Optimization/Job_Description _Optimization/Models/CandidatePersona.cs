
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Job_Description_Optimization.Models
{
    public class CandidatePersona
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // "Senior DevOps Engineer", "Junior Frontend Developer"

        [Required]
        [MaxLength(50)]
        public string ExperienceLevel { get; set; } // "Entry", "Mid", "Senior", "Executive"

        public string Description { get; set; }

        // JSON stored arrays for flexibility
        public string TechnicalSkillsJson { get; set; }
        public string SoftSkillsJson { get; set; }
        public string MotivatorsJson { get; set; }
        public string EducationJson { get; set; }

        [MaxLength(100)]
        public string LocationPreference { get; set; }

        [MaxLength(50)]
        public string WorkArrangement { get; set; } // "remote", "hybrid", "onsite"

        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }

        public string IndustryPreferencesJson { get; set; }
        public string CompanySizePreference { get; set; } // "startup", "medium", "large"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public virtual User User { get; set; }

        // Helper methods for JSON properties
        
        public List<string> TechnicalSkills
        {
            get => string.IsNullOrEmpty(TechnicalSkillsJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(TechnicalSkillsJson);
            set => TechnicalSkillsJson = JsonSerializer.Serialize(value);
        }

        
        public List<string> SoftSkills
        {
            get => string.IsNullOrEmpty(SoftSkillsJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(SoftSkillsJson);
            set => SoftSkillsJson = JsonSerializer.Serialize(value);
        }

        public List<string> Motivators
        {
            get => string.IsNullOrEmpty(MotivatorsJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(MotivatorsJson);
            set => MotivatorsJson = JsonSerializer.Serialize(value);
        }

        public List<string> Education
        {
            get => string.IsNullOrEmpty(EducationJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(EducationJson);
            set => EducationJson = JsonSerializer.Serialize(value);
        }

        public List<string> IndustryPreferences
        {
            get => string.IsNullOrEmpty(IndustryPreferencesJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(IndustryPreferencesJson);
            set => IndustryPreferencesJson = JsonSerializer.Serialize(value);
        }
    }
}