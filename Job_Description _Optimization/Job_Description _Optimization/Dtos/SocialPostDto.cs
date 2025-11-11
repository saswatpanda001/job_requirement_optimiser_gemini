// Fix: Correct the namespace (remove extra underscore)
namespace Job_Description_Optimization.DTOs
{
    public class SocialPostDto
    {
        public string LinkedInPost { get; set; }
        public string TwitterPost { get; set; }
        public string InstagramCaption { get; set; }
        public string Hashtags { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}