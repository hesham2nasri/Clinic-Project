using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClincApi.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SharedLayer.DTOs.Auth;

namespace ClincApi.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtTokenService(IOptions<JwtSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;
        }

        public AuthResponseDTO GenerateAuthResponse(AuthenticatedUserDTO user, string refreshToken, DateTime refreshTokenExpiresAt)
        {
            var accessToken = GenerateAccessToken(user, out DateTime accessTokenExpiresAt);

            return new AuthResponseDTO
            {
                AccessToken = accessToken,
                AccessTokenExpiresAt = accessTokenExpiresAt,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = refreshTokenExpiresAt,
                User = user
            };
        }

        // Kept for compatibility. It returns access token only, without refresh token.
        public AuthResponseDTO GenerateToken(AuthenticatedUserDTO user)
        {
            var accessToken = GenerateAccessToken(user, out DateTime accessTokenExpiresAt);

            return new AuthResponseDTO
            {
                AccessToken = accessToken,
                AccessTokenExpiresAt = accessTokenExpiresAt,
                User = user
            };
        }

        private string GenerateAccessToken(AuthenticatedUserDTO user, out DateTime expiresAt)
        {
            expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresInMinutes);
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            foreach (var role in user.Roles.Distinct())
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
