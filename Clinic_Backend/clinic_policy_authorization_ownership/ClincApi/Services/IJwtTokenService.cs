using SharedLayer.DTOs.Auth;
using UserBusinessLayer;

namespace ClincApi.Services
{
    public interface IJwtTokenService
    {
        AuthResponseDTO GenerateAuthResponse(AuthenticatedUserDTO user, string refreshToken, DateTime refreshTokenExpiresAt);
    
        AuthResponseDTO GenerateToken(AuthenticatedUserDTO user);
    }
}
