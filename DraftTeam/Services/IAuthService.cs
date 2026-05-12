using DraftTeam.DTOs;

namespace DraftTeam.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterDto request);
        Task<AuthResponseDto> Login(LoginDto request);
    }
}
