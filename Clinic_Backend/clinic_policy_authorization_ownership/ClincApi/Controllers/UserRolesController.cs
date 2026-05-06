using ClincApi.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using UserRolesBusinessLayer;
using SharedLayer.DTOs.UserRoles;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace ClincApi.Controllers
{
    [ApiController]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    [Route("api/UserRoles")]
    public class UserRolesController : ControllerBase
    {

        public class AddUserRoleRequest
        {
            public int UserID { get; set; }
            public int RoleID { get; set; }
        }

        [HttpGet("All")]
        public ActionResult<IEnumerable<UserRoleDTO>> GetAll()
        {
            var list = UserRole.GetAll();
            if (list.Count == 0) return NotFound("No user-role assignments found.");
            return Ok(list);
        }

        [HttpGet("User/{userId}")]
        public ActionResult<IEnumerable<UserRoleDTO>> GetRolesByUser(int userId)
        {
            var list = UserRole.GetRolesByUser(userId);
            if (list.Count == 0) return NotFound($"No roles found for user {userId}.");
            return Ok(list);
        }

        [HttpPost("Add Role To User")]
        public ActionResult AddUserRole([FromBody] AddUserRoleRequest request)
        {
            try
            {
                var ur = new UserRole
                {
                    UserID = request.UserID,
                    RoleID = request.RoleID
                };

                ur.Save();
                return Ok("Role added successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpDelete("Delete")]
        public ActionResult DeleteUserRole(int userId, int roleId)
        {
            if (!UserRole.Delete(userId, roleId)) return NotFound("No matching assignment found.");
            return Ok("Role removed from user.");
        }
    }
}
