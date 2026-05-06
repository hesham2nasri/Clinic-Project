namespace SharedLayer.DTOs.Roles
{
    public class RoleDTO
    {
        public RoleDTO(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }

        public int Id { get; set; }
        public string Name { get; set; }
    }
}
