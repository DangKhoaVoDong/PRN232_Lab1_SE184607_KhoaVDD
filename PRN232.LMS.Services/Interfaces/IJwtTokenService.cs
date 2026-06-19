using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(User user, out int expiresInSeconds);
        string GenerateRefreshToken();
    }
}
