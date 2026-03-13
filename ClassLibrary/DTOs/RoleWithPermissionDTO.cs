namespace ClassLibrary.DTOs
{
    public class RoleWithPermissionsDTO(int id = default, string name = "", List<PermissionDTO>? permissions = null)
    {
        public int Id { get; set; } = id;
        public string Name { get; set; } = name;
        public List<PermissionDTO> Permissions { get; set; } = permissions ?? [];
    }
}