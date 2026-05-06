using ClincApi.Authorization;
using ClincBusinessLayer.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SharedLayer.DTOs.Auth;
using SharedLayer.DTOs.Users;
using UserBusinessLayer;

namespace ClincApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public class UserController : ControllerBase
    {
        [HttpGet("All")]
        public ActionResult<List<UserDTO>> GetAllUsers()
        {
            return Ok(UserBusinessLayer.User.GetAllUsers());
        }

        [HttpGet("{id}")]
        public ActionResult<UserDTO> GetUserById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid user id.");

            UserDTO? user = UserBusinessLayer.User.GetUserById(id);

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        [HttpPost]
        public ActionResult AddUser(RegisterRequest request)
        {
            if (request == null)
                return BadRequest("Request body is required.");

            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Username, Email and Password are required.");
            }

            PasswordHasher.CreatePasswordHash(
                request.Password,
                out string passwordHash,
                out string passwordSalt
            );

            CreateUserDTO dto = new CreateUserDTO
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                IsActive = true
            };

            int newUserId = UserBusinessLayer.User.Register(dto);

            if (newUserId <= 0)
                return BadRequest("Failed to add user.");

            return Ok(new { UserId = newUserId });
        }

        [HttpPut("{id}")]
        public ActionResult UpdateUser(int id, UpdateUserDTO dto)
        {
            if (id <= 0)
                return BadRequest("Invalid user id.");

            if (dto == null)
                return BadRequest("Request body is required.");

            if (string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest("Username and Email are required.");
            }

            UserDTO? existingUser = UserBusinessLayer.User.GetUserById(id);

            if (existingUser == null)
                return NotFound("User not found.");

            dto.UserId = id;

            bool updated = UserBusinessLayer.User.UpdateUser(dto);

            if (!updated)
                return BadRequest("Failed to update user.");

            return Ok("User updated successfully.");
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteUser(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid user id.");

            UserDTO? existingUser = UserBusinessLayer.User.GetUserById(id);

            if (existingUser == null)
                return NotFound("User not found.");

            bool deleted = UserBusinessLayer.User.DeleteUser(id);

            if (!deleted)
                return BadRequest("Failed to delete user.");

            return Ok("User deleted successfully.");
        }

        [HttpPut("{id}/ChangePassword")]
        public ActionResult ChangePassword(int id, ChangePasswordRequest request)
        {
            if (id <= 0)
                return BadRequest("Invalid user id.");

            if (request == null || string.IsNullOrWhiteSpace(request.NewPassword))
                return BadRequest("New password is required.");

            UserDTO? existingUser = UserBusinessLayer.User.GetUserById(id);

            if (existingUser == null)
                return NotFound("User not found.");

            PasswordHasher.CreatePasswordHash(
                request.NewPassword,
                out string passwordHash,
                out string passwordSalt
            );

            ChangePasswordDTO dto = new ChangePasswordDTO
            {
                UserId = id,
                NewPasswordHash = passwordHash,
                NewPasswordSalt = passwordSalt
            };

            bool changed = UserBusinessLayer.User.ChangePassword(dto);

            if (!changed)
                return BadRequest("Failed to change password.");

            return Ok("Password changed successfully.");
        }
    }

    public class ChangePasswordRequest
    {
        public string NewPassword { get; set; } = string.Empty;
    }
}