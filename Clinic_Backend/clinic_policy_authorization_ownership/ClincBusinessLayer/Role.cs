using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RoleDataLayer;
using SharedLayer.DTOs.Roles;

namespace RoleBusinessLayer
{
    public class Role
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ID { get; set; }
        public string Name { get; set; }

        public RoleDTO RDTO
        {
            get { return new RoleDTO(this.ID, this.Name); }
        }

        public Role(RoleDTO dto, enMode mode = enMode.AddNew)
        {
            this.ID = dto.Id;
            this.Name = dto.Name;
            Mode = mode;
        }

        private bool _AddNew()
        {
            this.ID = RoleData.AddRole(RDTO);
            return this.ID != -1;
        }

        public static List<RoleDTO> GetAllRoles()
        {
            return RoleData.GetAllRoles();
        }

        public static Role Find(int id)
        {
            RoleDTO dto = RoleData.GetRoleById(id);

            if (dto != null)
                return new Role(dto, enMode.Update);

            return null;
        }

        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (_AddNew())
                {
                    Mode = enMode.Update;
                    return true;
                }
            }

            return false;
        }

        public static bool DeleteRole(int id)
        {
            return RoleData.DeleteRole(id);
        }
    }

}
