using System.ComponentModel.DataAnnotations;

namespace ClassLibrary.DTOs
{
    public class RoleDTO(int id = default, string name = "", string? description = null)
    {
        public int Id { get; set; } = id;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = name;

        public string? Description { get; set; } = description;
    }
}