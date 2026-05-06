using System.Collections.Generic;
using SharedLayer.DTOs.UserRoles;
using UserRolesDataLayer;

namespace UserRolesBusinessLayer
{
    public class UserRole
    {
        public int UserID { get; set; }
        public int RoleID { get; set; }

        public UserRoleDTO DTO => new UserRoleDTO
        {
            UserID = this.UserID,
            RoleID = this.RoleID
        };


        private AddUserRoleDTO InsertDTO => new AddUserRoleDTO
        {
            UserID = this.UserID,
            RoleID = this.RoleID
        };



        public bool Save()
        {
            int result = UserRolesData.AddUserRole(InsertDTO);

            if (result == 1)
                return true;

            if (result == -1)
                throw new Exception("Role already assigned to user.");

            return false;
        }


        public static bool Delete(int userId, int roleId)
        {
            return UserRolesData.DeleteUserRole(userId, roleId);
        }

        public static List<UserRoleDTO> GetRolesByUser(int userId)
        {
            return UserRolesData.GetRolesByUser(userId);
        }

        public static List<UserRoleDTO> GetAll()
        {
            return UserRolesData.GetAllUserRoles();
        }
    }
}
