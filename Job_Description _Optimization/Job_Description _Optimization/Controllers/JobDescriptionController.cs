using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Job_Description_Optimization.Models.Services;
using System.Security.Claims;
using Job_Description_Optimization.DTOs;
using Microsoft.Extensions.Logging; // Add this for ILogger
using Job_Description_Optimization.Models.Services;


namespace Job_Description_Optimization.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class JobDescriptionController : ControllerBase
    {
        private readonly AnalysisService _analysisService;
        private readonly ILogger<JobDescriptionController> _logger; // Add logger

        public JobDescriptionController(AnalysisService analysisService, ILogger<JobDescriptionController> logger)
        {
            _analysisService = analysisService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim.Value);
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeJobDescription([FromBody] JobDescriptionAnalyzeDto dto)
        {
            try
            {
                var userId = GetUserId();
                var result = await _analysisService.AnalyzeJobDescriptionAsync(dto.Content, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateJobDescription([FromBody] BuilderDto dto)
        {
            try
            {
                var userId = GetUserId();
                var result = await _analysisService.GenerateJobDescriptionAsync(dto, userId);
                return Ok(new
                {
                    jobDescription = result.Content,
                    id = result.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("regenerate")]
        public async Task<IActionResult> RegenerateJobDescription([FromBody] BuilderDto dto)
        {
            try
            {
                var userId = GetUserId();
                var result = await _analysisService.GenerateJobDescriptionAsync(dto, userId, regenerate: true);
                return Ok(new
                {
                    jobDescription = result.Content,
                    id = result.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("{id}/apply-suggestions")]
        public async Task<IActionResult> ApplySuggestions(int id, [FromBody] ApplySuggestionsDto dto)
        {
            try
            {
                var userId = GetUserId();
                var result = await _analysisService.ApplySuggestionsAsync(id, dto.SuggestionIds, userId);
                return Ok(new { updatedContent = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("{id}/post")]
        public async Task<IActionResult> PostJobDescription(int id, [FromBody] PostJobDto dto)
        {
            try
            {
                var userId = GetUserId();
                var result = await _analysisService.PostJobDescriptionAsync(id, dto, userId);
                return Ok(new
                {
                    message = dto.Status == "immediate" ? "Job posted successfully on Guhuza" : "Job saved as draft",
                    jobId = result.Id,
                    status = result.Status
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllJobDescriptions()
        {
            try
            {
                var userId = GetUserId();
                var jobs = await _analysisService.GetUserJobDescriptionsAsync(userId);
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetJobDescription(int id)
        {
            try
            {
                var userId = GetUserId();
                var job = await _analysisService.GetJobDescriptionByIdAsync(id, userId);

                if (job == null)
                    return NotFound(new { error = "Job description not found" });

                return Ok(job);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJobDescription(int id)
        {
            try
            {
                var userId = GetUserId();
                await _analysisService.DeleteJobDescriptionAsync(id, userId);
                return Ok(new { message = "Job description deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{id}/export")]
        public async Task<IActionResult> ExportReport(int id)
        {
            try
            {
                var userId = GetUserId();
                var report = await _analysisService.GenerateReportAsync(id, userId);
                return File(report, "text/plain", $"guhuza-jd-report-{id}.txt");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("generate-social-posts")]
        public async Task<IActionResult> GenerateSocialPostsFromContent([FromBody] GenerateSocialPostsRequestDto request)
        {
            try
            {
                var userId = GetUserId(); // Still validate user is authenticated

                // Use the AnalysisService instead of direct AI service
                var socialPosts = await _analysisService.GenerateSocialPostsFromContentAsync(request.JobDescription, request.Tone, userId);
                return Ok(socialPosts);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating social posts: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        public class GenerateSocialPostsRequestDto
        {
            public string JobDescription { get; set; }
            public string Tone { get; set; } = "professional";
        }



    }
}