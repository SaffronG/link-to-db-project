using System.ComponentModel.DataAnnotations;
namespace ClassLibrary.DTOs
{
    public class CharacterDTO
    {

        public Guid Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Class { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Level { get; set; }

        [Range(1, int.MaxValue)]
        public int Health { get; set; }

        [Range(0, int.MaxValue)]
        public int Mana { get; set; }
    }
}
