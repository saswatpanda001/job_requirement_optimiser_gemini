using Job_Description_Optimization.DTOs;

namespace Job_Description_Optimization.Models.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<UserDto> GetUserByIdAsync(int userId);
    }
}