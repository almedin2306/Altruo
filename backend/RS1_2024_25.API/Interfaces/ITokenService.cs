using RS1_2024_25.API.Data.Models;

namespace RS1_2024_25.API.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
        string CreateRefreshToken();
    }
}