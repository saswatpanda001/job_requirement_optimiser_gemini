using Job_Description_Optimization.DTOs;

namespace Job_Description_Optimization.Models.Services
{
    public interface IAIService
    {
        Task<string> AnalyzeJobDescriptionAsync(string content);
        Task<string> GenerateJobDescriptionAsync(string prompt);

        Task<SocialPostDto> GenerateSocialPostsAsync(string jobDescription, string tone = "professional");



    }
}

