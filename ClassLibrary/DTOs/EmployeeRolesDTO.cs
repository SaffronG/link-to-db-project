namespace ClassLibrary.DTOs
{
    public class EmployeeRolesDTO(int id = default, string name = "", List<RoleWithPermissionsDTO>? roles = null)
    {
        public int Id { get; set; } = id;
        public string Name { get; set; } = name;
        public List<RoleWithPermissionsDTO> Roles { get; set; } = roles ?? [];
    }
}