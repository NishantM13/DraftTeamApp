using DraftTeam.Models;

namespace DraftTeam.Services
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
