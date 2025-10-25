// Services/IAuthService.cs
using OnlineLibrarySystem.DTOs;

namespace OnlineLibrarySystem.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterDto registerDto);
        Task<AuthResponseDto> Login(LoginDto loginDto);
        string GenerateJwtToken(int userId, string email, string role);
    }
}
