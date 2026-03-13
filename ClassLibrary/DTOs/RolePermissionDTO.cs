using System.ComponentModel.DataAnnotations;

namespace ClassLibrary.DTOs
{
    public class RolePermissionDTO(int id = default, int roleId = default, int permissionId = default)
    {
        public int Id { get; set; } = id;

        [Required]
        public int RoleId { get; set; } = roleId;

        [Required]
        public int PermissionId { get; set; } = permissionId;
    }
}