using MatrixAuthority.API.Models;

namespace MatrixAuthority.API.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        int? ValidateToken(string token);
    }
}
