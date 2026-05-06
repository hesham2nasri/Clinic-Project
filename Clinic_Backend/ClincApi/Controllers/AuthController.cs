using AuthBusinessLayer;
using ClincApi.Services;
using ClincBusinessLayer.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedLayer.DTOs.Auth;
using SharedLayer.DTOs.Users;
using UserBusinessLayer;
using UserDataLayer;

namespace ClincApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenService _jwtTokenService;

        public AuthController(IJwtTokenService jwtTokenService)
        {
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("Register")]
        public IActionResult Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Username, email and password are required.");
            }

            var existingUser = UserData.GetUserForLogin(request.Email);

            if (existingUser != null)
                return BadRequest("Username or email already exists.");

            PasswordHasher.CreatePasswordHash(
                request.Password,
                out string passwordHash,
                out string passwordSalt
            );

            int newUserId = UserBusinessLayer.User.Register(new CreateUserDTO
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                IsActive = true
            });

            if (newUserId <= 0)
                return StatusCode(500, "Failed to register user.");

            return Ok(new
            {
                Message = "User registered successfully.",
                UserId = newUserId
            });
        }

        /*{
  "usernameOrEmail": "Hesham2002@gmail.com",
  "password": "H@1234"
}
        */

        [HttpPost("Login")]
        public ActionResult<AuthResponseDTO> Login(LoginRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userData = UserData.GetUserForLogin(request.UsernameOrEmail);

            if (userData == null)
                return Unauthorized("Invalid username/email or password.");

            if (!userData.IsActive)
                return Unauthorized("User is inactive.");

            bool isPasswordValid = PasswordHasher.VerifyPassword(
                request.Password,
                userData.PasswordHash,
                userData.PasswordSalt
            );

            if (!isPasswordValid)
                return Unauthorized("Invalid username/email or password.");

            var user = new AuthenticatedUserDTO
            {
                UserId = userData.UserId,
                Username = userData.Username,
                Email = userData.Email,
                IsActive = userData.IsActive,
                Roles = userData.Roles
            };

            var refreshToken = RefreshToken.CreateForUser(user.UserId);

            return Ok(_jwtTokenService.GenerateAuthResponse(
                user,
                refreshToken.RawToken,
                refreshToken.ExpiresAt
            ));
        }

        [HttpPost("Refresh")]
        public ActionResult<AuthResponseDTO> Refresh(RefreshTokenRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = RefreshToken.ValidateAndRotate(
                request.RefreshToken,
                out string newRefreshToken,
                out DateTime newRefreshTokenExpiresAt
            );

            if (user == null)
                return Unauthorized("Invalid or expired refresh token.");

            return Ok(_jwtTokenService.GenerateAuthResponse(
                user,
                newRefreshToken,
                newRefreshTokenExpiresAt
            ));
        }

        [HttpPost("Logout")]
        public IActionResult Logout(LogoutRequestDTO request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            RefreshToken.Revoke(request.RefreshToken);

            return Ok("Logged out successfully.");
        }
    }
}