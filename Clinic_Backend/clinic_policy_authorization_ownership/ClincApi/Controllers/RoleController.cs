using ClincApi.Authorization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RoleBusinessLayer;
using SharedLayer.DTOs.Roles;

namespace ClincApi.Controllers
{
    [ApiController]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    [Route("api/Roles")]
    public class RolesController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllRoles")] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]

    
        public ActionResult<IEnumerable<RoleDTO>> GetAllRoles()
        {
            
            List<RoleDTO> RoleList = RoleBusinessLayer.Role.GetAllRoles();
            if (RoleList.Count == 0)
            {
                return NotFound("No Roles Found!");
            }
            return Ok(RoleList); 

        }


        [HttpGet("{id}", Name = "GetRoleById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<RoleDTO> GetRoleById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

          
            RoleBusinessLayer.Role role = RoleBusinessLayer.Role.Find(id);

            if (role == null)
            {
                return NotFound($"Role with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            RoleDTO RDTO = role.RDTO;

            //we return the DTO not the role object.
            return Ok(RDTO);

        }

        //for add new we use Http Post

        [HttpPost(Name = "AddRole")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<RoleDTO> AddRole(RoleDTO newRoleDTO)
        {
          
            if (newRoleDTO == null || string.IsNullOrEmpty(newRoleDTO.Name) )
            {
                return BadRequest("Invalid role data.");
            }

          

            RoleBusinessLayer.Role role = new RoleBusinessLayer.Role(new RoleDTO(newRoleDTO.Id, newRoleDTO.Name));
            role.Save();

            newRoleDTO.Id = role.ID;

         
            return CreatedAtRoute("GetRoleById", new { id = newRoleDTO.Id }, newRoleDTO);

        }

        //here we use HttpDelete method
        [HttpDelete("{id}", Name = "DeleteRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteRole(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }


            if (RoleBusinessLayer.Role.DeleteRole(id))

                return Ok($"Role with ID {id} has been deleted.");
            else
                return NotFound($"Role with ID {id} not found. no rows deleted!");
        }
    }

}
