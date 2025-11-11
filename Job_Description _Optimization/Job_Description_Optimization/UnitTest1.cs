using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Security.Claims;
using Job_Description_Optimization.Controllers;
using Job_Description_Optimization.Models.Services;
using Job_Description_Optimization.DTOs;
using System.Collections.Generic;


namespace Job_Description_Optimization.Tests
{
    public class JobDescriptionControllerTests
    {
        private readonly Mock<AnalysisService> _mockService;
        private readonly Mock<ILogger<JobDescriptionController>> _mockLogger;
        private readonly JobDescriptionController _controller;

        public JobDescriptionControllerTests()
        {
            _mockService = new Mock<AnalysisService>(null, null, null);
            _mockLogger = new Mock<ILogger<JobDescriptionController>>();
            _controller = new JobDescriptionController(_mockService.Object, _mockLogger.Object);

            // Fake user
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            }, "mock"));
            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        // 1️⃣ AnalyzeJobDescription - success
        [Fact]
        public async Task AnalyzeJobDescription_ReturnsOk()
        {
            var dto = new JobDescriptionAnalyzeDto { Content = "JD content" };
            var response = new { Score = 85, Suggestions = new[] { "Add teamwork skills" } };

            _mockService.Setup(s => s.AnalyzeJobDescriptionAsync(It.IsAny<string>(), 1))
                        .ReturnsAsync(response);

            var result = await _controller.AnalyzeJobDescription(dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        // 2️⃣ AnalyzeJobDescription - failure
        [Fact]
        public async Task AnalyzeJobDescription_OnError_Returns500()
        {
            var dto = new JobDescriptionAnalyzeDto { Content = "JD" };
            _mockService.Setup(s => s.AnalyzeJobDescriptionAsync(It.IsAny<string>(), 1))
                        .ThrowsAsync(new System.Exception("AI error"));

            var result = await _controller.AnalyzeJobDescription(dto);
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        // 3️⃣ GenerateJobDescription - success
        [Fact]
        public async Task GenerateJobDescription_ReturnsOk()
        {
            var dto = new JobDescriptionBuilderDto { Role = "Software Engineer" };
            var output = new { Title = "Software Engineer", Description = "Builds APIs" };

            _mockService.Setup(s => s.GenerateJobDescriptionAsync(dto, 1))
                        .ReturnsAsync(output);

            var result = await _controller.GenerateJobDescription(dto);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        // 4️⃣ GenerateJobDescription - failure
        [Fact]
        public async Task GenerateJobDescription_OnException_Returns500()
        {
            var dto = new JobDescriptionBuilderDto { Role = "Dev" };
            _mockService.Setup(s => s.GenerateJobDescriptionAsync(It.IsAny<JobDescriptionBuilderDto>(), 1))
                        .ThrowsAsync(new System.Exception("LLM failed"));

            var result = await _controller.GenerateJobDescription(dto);
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        // 5️⃣ GetJobDescription - success
        [Fact]
        public async Task GetJobDescription_ReturnsOk()
        {
            var jd = new { Id = 1, Title = "Dev" };
            _mockService.Setup(s => s.GetJobDescriptionByIdAsync(1, 1))
                        .ReturnsAsync(jd);

            var result = await _controller.GetJobDescription(1);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, ok.StatusCode);
        }

        // 6️⃣ GetJobDescription - not found
        [Fact]
        public async Task GetJobDescription_NotFound_Returns404()
        {
            _mockService.Setup(s => s.GetJobDescriptionByIdAsync(1, 1))
                        .ReturnsAsync((object)null);

            var result = await _controller.GetJobDescription(1);
            Assert.IsType<NotFoundResult>(result);
        }

        // 7️⃣ DeleteJobDescription - success
        [Fact]
        public async Task DeleteJobDescription_ReturnsNoContent()
        {
            _mockService.Setup(s => s.DeleteJobDescriptionAsync(1, 1))
                        .ReturnsAsync(true);

            var result = await _controller.DeleteJobDescription(1);
            Assert.IsType<NoContentResult>(result);
        }

        // 8️⃣ DeleteJobDescription - failure (not found)
        [Fact]
        public async Task DeleteJobDescription_NotFound_Returns404()
        {
            _mockService.Setup(s => s.DeleteJobDescriptionAsync(1, 1))
                        .ReturnsAsync(false);

            var result = await _controller.DeleteJobDescription(1);
            Assert.IsType<NotFoundResult>(result);
        }

        // 9️⃣ GenerateSocialPostsFromContent - success
        [Fact]
        public async Task GenerateSocialPostsFromContent_ReturnsOk()
        {
            var dto = new SocialPostRequestDto { Content = "Hiring developers!" };
            var posts = new List<string> { "We’re hiring!", "Join our tech team!" };

            _mockService.Setup(s => s.GenerateSocialPostsFromContent(dto.Content, 1))
                        .ReturnsAsync(posts);

            var result = await _controller.GenerateSocialPostsFromContent(dto);
            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<List<string>>(ok.Value);
            Assert.Equal(2, value.Count);
        }

        // 🔟 GenerateSocialPostsFromContent - exception
        [Fact]
        public async Task GenerateSocialPostsFromContent_OnError_Returns500()
        {
            var dto = new SocialPostRequestDto { Content = "Broken post" };
            _mockService.Setup(s => s.GenerateSocialPostsFromContent(dto.Content, 1))
                        .ThrowsAsync(new System.Exception("AI error"));

            var result = await _controller.GenerateSocialPostsFromContent(dto);
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        public JobDescriptionControllerTests()
        {
            _mockAnalysisService = new Mock<AnalysisService>(null, null, null);
            _mockLogger = new Mock<ILogger<JobDescriptionController>>();
            _controller = new JobDescriptionController(_mockAnalysisService.Object, _mockLogger.Object);

            // Fake authentication (since controller uses GetUserId)
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            }, "mock"));
            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Fact]
        public async Task AnalyzeJobDescription_ReturnsOkResult()
        {
            // Arrange
            var dto = new JobDescriptionAnalyzeDto { Content = "Sample JD" };
            var fakeResponse = new { Score = 90, Suggestions = new[] { "Add SQL keyword" } };

            _mockAnalysisService
                .Setup(s => s.AnalyzeJobDescriptionAsync(It.IsAny<string>(), It.IsAny<int>()))
                .ReturnsAsync(fakeResponse);

            // Act
            var result = await _controller.AnalyzeJobDescription(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task AnalyzeJobDescription_WhenException_Returns500()
        {
            // Arrange
            var dto = new JobDescriptionAnalyzeDto { Content = "Broken" };
            _mockAnalysisService
                .Setup(s => s.AnalyzeJobDescriptionAsync(It.IsAny<string>(), It.IsAny<int>()))
                .ThrowsAsync(new System.Exception("API failed"));

            // Act
            var result = await _controller.AnalyzeJobDescription(dto);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }












    }
}
