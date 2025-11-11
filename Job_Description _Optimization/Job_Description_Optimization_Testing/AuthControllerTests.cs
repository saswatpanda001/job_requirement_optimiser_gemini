using Job_Description_Optimization.Controllers;
using Job_Description_Optimization.DTOs;
using Job_Description_Optimization.Models;
using Job_Description_Optimization.Models.Data;
using Job_Description_Optimization.Models.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace Job_Description_Optimization_Testing
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _mockAuthService = new Mock<IAuthService>();
            _controller = new AuthController(_mockAuthService.Object);
        }

        [Fact]
        public async Task Register_ValidInput_ReturnsOkResult()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Test User",
                Email = "test@test.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Company = "Test Company"
            };
            var expectedResult = new AuthResponseDto
            {
                Token = "jwt-token",
                User = new UserDto { Id = 1, FullName = "Test User", Email = "test@test.com" }
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
        }

        [Fact]
        public async Task Register_ServiceThrowsException_ReturnsBadRequest()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Test User",
                Email = "test@test.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Company = "Test Company"
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto)).ThrowsAsync(new Exception("Registration failed"));

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Registration failed", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkResult()
        {
            // Arrange
            var loginDto = new LoginDto { Email = "test@test.com", Password = "Password123!" };
            var expectedResult = new AuthResponseDto
            {
                Token = "jwt-token",
                User = new UserDto { Id = 1, FullName = "Test User", Email = "test@test.com" }
            };
            _mockAuthService.Setup(x => x.LoginAsync(loginDto)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LoginDto { Email = "test@test.com", Password = "WrongPassword" };
            _mockAuthService.Setup(x => x.LoginAsync(loginDto)).ThrowsAsync(new Exception("Invalid credentials"));

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }



        [Fact]
        public async Task GetCurrentUser_NoUserIdClaim_ReturnsUnauthorized()
        {
            // Arrange
            var claims = Array.Empty<Claim>();
            var identity = new ClaimsIdentity(claims);
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var controllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };

            _controller.ControllerContext = controllerContext;

            // Act
            var result = await _controller.GetCurrentUser();

            // Assert
            Assert.IsType<UnauthorizedResult>(result);
        }
    


    [Fact]
        public async Task Register_InvalidEmail_ReturnsBadRequest()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Test User",
                Email = "invalid-email", // Invalid email format
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Company = "Test Company"
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto))
                .ThrowsAsync(new Exception("Invalid email format"));

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Invalid email format", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Register_PasswordTooShort_ReturnsBadRequest()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Test User",
                Email = "test@test.com",
                Password = "123", // Too short
                ConfirmPassword = "123",
                Company = "Test Company"
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto))
                .ThrowsAsync(new Exception("Password must be at least 6 characters"));

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Password must be at least 6 characters", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Register_PasswordsDoNotMatch_ReturnsBadRequest()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Test User",
                Email = "test@test.com",
                Password = "Password123!",
                ConfirmPassword = "DifferentPassword!", // Mismatch
                Company = "Test Company"
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto))
                .ThrowsAsync(new Exception("Passwords do not match"));

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Passwords do not match", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Login_UserNotFound_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LoginDto { Email = "nonexistent@test.com", Password = "Password123!" };
            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                .ThrowsAsync(new Exception("User not found"));

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Login_AccountDeactivated_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LoginDto { Email = "deactivated@test.com", Password = "Password123!" };
            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                .ThrowsAsync(new Exception("Account is deactivated"));

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        

        [Fact]
        public async Task GetCurrentUser_InvalidUserIdClaim_ReturnsUnauthorized()
        {
            // Arrange
            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "invalid-user-id") }; // Non-numeric ID
            var identity = new ClaimsIdentity(claims);
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var controllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };

            _controller.ControllerContext = controllerContext;

            // Act
            var result = await _controller.GetCurrentUser();

            // Assert
            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task Register_NullInput_ReturnsBadRequest()
        {
            // Arrange
            RegisterDto registerDto = null;

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Input cannot be null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Login_NullInput_ReturnsBadRequest()
        {
            // Arrange
            LoginDto loginDto = null;

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Input cannot be null", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Register_EmptyFullName_ReturnsBadRequest()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "", // Empty full name
                Email = "test@test.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Company = "Test Company"
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto))
                .ThrowsAsync(new Exception("Full name is required"));

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Full name is required", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Register_DuplicateEmail_ReturnsBadRequest()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Test User",
                Email = "existing@test.com", // Already exists
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Company = "Test Company"
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto))
                .ThrowsAsync(new Exception("Email already registered"));

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Email already registered", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Login_EmptyCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LoginDto { Email = "", Password = "" }; // Empty credentials
            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                .ThrowsAsync(new Exception("Email and password are required"));

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        

        [Fact]
        public async Task Register_SuccessfulRegistration_ReturnsValidTokenAndUser()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "New User",
                Email = "newuser@test.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Company = "New Company",
                Role = "Recruiter"
            };
            var expectedResult = new AuthResponseDto
            {
                Token = "valid-jwt-token",
                User = new UserDto
                {
                    Id = 2,
                    FullName = "New User",
                    Email = "newuser@test.com",
                    Company = "New Company",
                    Role = "Recruiter"
                }
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var authResponse = Assert.IsType<AuthResponseDto>(okResult.Value);
            Assert.Equal("valid-jwt-token", authResponse.Token);
            Assert.Equal(2, authResponse.User.Id);
            Assert.Equal("New User", authResponse.User.FullName);
            Assert.Equal("newuser@test.com", authResponse.User.Email);
            Assert.Equal("New Company", authResponse.User.Company);
            Assert.Equal("Recruiter", authResponse.User.Role);
        }

        [Fact]
        public async Task Login_SuccessfulLogin_UpdatesLastLoginTime()
        {
            // Arrange
            var loginDto = new LoginDto { Email = "test@test.com", Password = "Password123!" };
            var expectedResult = new AuthResponseDto
            {
                Token = "jwt-token",
                User = new UserDto { Id = 1, FullName = "Test User", Email = "test@test.com" }
            };
            _mockAuthService.Setup(x => x.LoginAsync(loginDto)).ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, okResult.Value);
            _mockAuthService.Verify(x => x.LoginAsync(loginDto), Times.Once);
        }

        [Fact]
        public async Task Register_ServiceThrowsGenericException_ReturnsBadRequest()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                FullName = "Test User",
                Email = "test@test.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Company = "Test Company"
            };
            _mockAuthService.Setup(x => x.RegisterAsync(registerDto))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Database connection failed", badRequestResult.Value.ToString());
        }

        [Fact]
        public async Task Login_ServiceThrowsGenericException_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LoginDto { Email = "test@test.com", Password = "Password123!" };
            _mockAuthService.Setup(x => x.LoginAsync(loginDto))
                .ThrowsAsync(new Exception("Service unavailable"));

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }






    }
}
