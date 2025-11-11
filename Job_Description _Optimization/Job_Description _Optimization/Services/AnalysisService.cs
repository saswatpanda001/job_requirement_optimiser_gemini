
using Job_Description_Optimization.DTOs;
using Job_Description_Optimization.Models.Data;
using Job_Description_Optimization.Models.Services;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Net.Http;
using System.Text;
using System.Text.Json;



namespace Job_Description_Optimization.Models.Services
{
    public class AnalysisService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAIService _aiService;
        private readonly ILogger<AnalysisService> _logger;

        public AnalysisService(
            ApplicationDbContext context,
            IAIService aiService,
            ILogger<AnalysisService> logger)
        {
            _context = context;
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<AnalysisResultDto> AnalyzeJobDescriptionAsync(string content, int userId)
        {
            try
            {
                // Save job description
                var jobDescription = new JobDescription
                {
                    UserId = userId,
                    Title = ExtractTitle(content),
                    Content = content,
                    Status = "draft",
                    CreatedAt = DateTime.UtcNow,
                    Department="HR"
                };

                _context.JobDescriptions.Add(jobDescription);
                await _context.SaveChangesAsync();

                // Call AI service for analysis
                var aiAnalysis = await _aiService.AnalyzeJobDescriptionAsync(content);

                // Parse AI response
                var analysisResult = ParseAIAnalysis(aiAnalysis);

                // Save analysis result
                var dbAnalysisResult = new AnalysisResult
                {
                    JobDescriptionId = jobDescription.Id,
                    OverallScore = analysisResult.OverallScore,
                    MatchabilityScore = analysisResult.MatchabilityScore,
                    Categories = JsonSerializer.Serialize(analysisResult.Categories),
                    Suggestions = JsonSerializer.Serialize(analysisResult.Categories.SelectMany(c => c.Issues)),
                    MatchabilityHints = JsonSerializer.Serialize(analysisResult.MatchabilityHints),
                    AnalyzedAt = DateTime.UtcNow
                };

                _context.AnalysisResults.Add(dbAnalysisResult);
                jobDescription.AnalysisScore = analysisResult.OverallScore;

                await _context.SaveChangesAsync();

                analysisResult.Id = dbAnalysisResult.Id;
                return analysisResult;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error analyzing job description: {ex.Message}");
                throw;
            }
        }

        public async Task<JobDescription> GenerateJobDescriptionAsync(BuilderDto dto, int userId, bool regenerate = false)
        {
            try
            {
                var prompt = BuildGenerationPrompt(dto);
                var generatedContent = await _aiService.GenerateJobDescriptionAsync(prompt);

                var jobDescription = new JobDescription
                {
                    UserId = userId,
                    Title = dto.JobTitle,
                    Content = generatedContent,
                    Department = dto.Industry,
                    Location = dto.Location,
                    EmploymentType = dto.EmploymentType,
                    WorkType = dto.WorkType,
                    Industry = dto.Industry,
                    ExperienceLevel = DetermineExperienceLevel(dto.JobTitle),
                    Status = "draft",
                    CreatedAt = DateTime.UtcNow
                };

                _context.JobDescriptions.Add(jobDescription);
                await _context.SaveChangesAsync();

                return jobDescription;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating job description: {ex.Message}");
                throw;
            }
        }

        public async Task<string> ApplySuggestionsAsync(int jobDescriptionId, List<int> suggestionIds, int userId)
        {
            var jobDescription = await _context.JobDescriptions
                .FirstOrDefaultAsync(j => j.Id == jobDescriptionId && j.UserId == userId);

            if (jobDescription == null)
                throw new Exception("Job description not found");

            var analysisResult = await _context.AnalysisResults
                .Where(a => a.JobDescriptionId == jobDescriptionId)
                .OrderByDescending(a => a.AnalyzedAt)
                .FirstOrDefaultAsync();

            if (analysisResult == null)
                throw new Exception("Analysis result not found");

            var suggestions = JsonSerializer.Deserialize<List<IssueDto>>(analysisResult.Suggestions);
            var updatedContent = jobDescription.Content;

            foreach (var suggestionId in suggestionIds)
            {
                var suggestion = suggestions.FirstOrDefault(s => s.Id == suggestionId);
                if (suggestion != null && !string.IsNullOrEmpty(suggestion.Suggested))
                {
                    if (!string.IsNullOrEmpty(suggestion.Original))
                    {
                        updatedContent = updatedContent.Replace(suggestion.Original, suggestion.Suggested);
                    }
                    else
                    {
                        updatedContent += "\n\n" + suggestion.Suggested;
                    }
                }
            }

            jobDescription.Content = updatedContent;
            jobDescription.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return updatedContent;
        }

        public async Task<JobDescription> PostJobDescriptionAsync(int id, PostJobDto dto, int userId)
        {
            var jobDescription = await _context.JobDescriptions
                .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);

            if (jobDescription == null)
                throw new Exception("Job description not found");

            jobDescription.LocationRadius = dto.LocationRadius;
            jobDescription.Status = dto.Status;
            jobDescription.UpdatedAt = DateTime.UtcNow;

            if (dto.Status == "immediate")
            {
                jobDescription.PostedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return jobDescription;
        }

        public async Task<List<JobDescription>> GetUserJobDescriptionsAsync(int userId)
        {
            return await _context.JobDescriptions
                .Where(j => j.UserId == userId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<JobDescription> GetJobDescriptionByIdAsync(int id, int userId)
        {
            return await _context.JobDescriptions
                .Include(j => j.AnalysisResults)
                .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);
        }

        public async Task DeleteJobDescriptionAsync(int id, int userId)
        {
            var jobDescription = await _context.JobDescriptions
                .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);

            if (jobDescription == null)
                throw new Exception("Job description not found");

            _context.JobDescriptions.Remove(jobDescription);
            await _context.SaveChangesAsync();
        }

        public async Task<byte[]> GenerateReportAsync(int analysisId, int userId)
        {
            var analysis = await _context.AnalysisResults
                .Include(a => a.JobDescription)
                .FirstOrDefaultAsync(a => a.Id == analysisId && a.JobDescription.UserId == userId);

            if (analysis == null)
                throw new Exception("Analysis result not found");

            var categories = JsonSerializer.Deserialize<List<CategoryDto>>(analysis.Categories);
            var matchabilityHints = JsonSerializer.Deserialize<MatchabilityHintsDto>(analysis.MatchabilityHints);

            var reportContent = $@"
GUHUZA JD QUALITY REPORT
=========================
Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}
Job Title: {analysis.JobDescription.Title}

OVERALL SCORES
--------------
Overall Quality Score: {analysis.OverallScore}/100
Matchability Score: {analysis.MatchabilityScore}/100

CATEGORY BREAKDOWN
------------------
{string.Join("\n", categories.Select(c => $@"
{c.Name}: {c.Score}/{c.MaxScore} ({c.Priority})
Issues Found: {c.Issues.Count}
{string.Join("\n", c.Issues.Select(i => $"  • {i.Text}\n    Suggestion: {i.Suggestion}"))}
"))}

MATCHABILITY INSIGHTS
---------------------
Key Fields Coverage: {matchabilityHints.KeyFieldsCoverage}%
Readiness Level: {matchabilityHints.ReadinessLevel}
Missing Keywords: {string.Join(", ", matchabilityHints.MissingKeywords)}

RECOMMENDATIONS
---------------
{string.Join("\n", matchabilityHints.Suggestions.Select((s, idx) => $"{idx + 1}. {s}"))}

---
Report generated by Guhuza JD Optimizer
© 2025 Guhuza Team - Conestoga College
";

            return System.Text.Encoding.UTF8.GetBytes(reportContent);
        }

        private AnalysisResultDto ParseAIAnalysis(string aiResponse)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                return JsonSerializer.Deserialize<AnalysisResultDto>(aiResponse, options);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error parsing AI response: {ex.Message}");

                // Return default analysis if parsing fails
                return new AnalysisResultDto
                {
                    OverallScore = 70,
                    MatchabilityScore = 65,
                    Categories = new List<CategoryDto>
                    {
                        new CategoryDto
                        {
                            Name = "General Analysis",
                            Score = 7,
                            MaxScore = 10,
                            Priority = "Recommended",
                            Issues = new List<IssueDto>
                            {
                                new IssueDto
                                {
                                    Id = 1,
                                    Text = "Job description needs review",
                                    Severity = "recommended",
                                    Suggestion = "Consider adding more specific details",
                                    Original = "",
                                    Suggested = "Add specific requirements and responsibilities",
                                    Accepted = null
                                }
                            }
                        }
                    },
                    MatchabilityHints = new MatchabilityHintsDto
                    {
                        KeyFieldsCoverage = 70,
                        MissingKeywords = new List<string> { "skills", "experience" },
                        ReadinessLevel = "Good",
                        Suggestions = new List<string>
                        {
                            "Add specific technical requirements",
                            "Include years of experience needed"
                        }
                    }
                };
            }
        }


        // Add this method to your existing AnalysisService class
        public async Task<SocialPostDto> GenerateSocialPostsFromContentAsync(string jobDescription, string tone, int userId)
        {
            try
            {
                _logger.LogInformation($"Generating social posts for user {userId}, tone: {tone}");

                if (string.IsNullOrWhiteSpace(jobDescription))
                    throw new Exception("Job description cannot be empty");

                // Use the AI service through dependency injection
                var socialPosts = await _aiService.GenerateSocialPostsAsync(jobDescription, tone);

                _logger.LogInformation("Successfully generated social posts");
                return socialPosts;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GenerateSocialPostsFromContentAsync: {ex.Message}");
                throw;
            }
        }












        private string BuildGenerationPrompt(BuilderDto dto)
        {
            return $@"
Generate a professional, inclusive, and comprehensive job description with the following details:

Job Title: {dto.JobTitle}
Location: {dto.Location}
Work Type: {dto.WorkType}
Employment Type: {dto.EmploymentType}
Industry: {dto.Industry}
Responsibilities: {dto.Responsibilities ?? "Generate appropriate responsibilities based on job title"}
Skills: {dto.Skills ?? "Generate appropriate skill requirements based on job title and industry"}
Salary Range: {dto.SalaryRange ?? "Competitive salary based on experience"}
Additional Notes: {dto.AdditionalNotes ?? "None"}

Requirements:
- Use inclusive, bias-free language (no gender, age, or cultural bias)
- Include clear 2-4 sentence role summary with purpose and business impact
- List 6-10 action-oriented, measurable responsibilities
- Separate must-have (Required) from nice-to-have (Preferred) qualifications
- Include authentic company culture section
- List benefits and perks clearly
- Specify working conditions (location, hours, work arrangement)
- Ensure SEO optimization with relevant industry keywords
- Use professional formatting with clear section headers

Format:
[Job Title]

Location: [Location] | [Work Type]
Employment Type: [Employment Type]

About the Role:
[2-4 sentences about purpose and impact]

Key Responsibilities:
- [6-10 bullet points with action verbs]

Required Qualifications:
- [Must-have skills and requirements]

Preferred Qualifications:
- [Nice-to-have skills]

What We Offer:
- [Salary range if provided]
- [Benefits and perks]

Working Conditions:
[Specific details about location, hours, travel]

[Diversity and inclusion statement]
";
        }

        private string ExtractTitle(string content)
        {
            var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            return lines.FirstOrDefault()?.Trim() ?? "Untitled Position";
        }

        private string DetermineExperienceLevel(string jobTitle)
        {
            var title = jobTitle.ToLower();
            if (title.Contains("senior") || title.Contains("lead") || title.Contains("principal"))
                return "Senior-level";
            if (title.Contains("junior") || title.Contains("entry") || title.Contains("associate"))
                return "Entry-level";
            if (title.Contains("manager") || title.Contains("director") || title.Contains("vp") || title.Contains("chief"))
                return "Executive";
            return "Mid-level";
        }
    }
}





