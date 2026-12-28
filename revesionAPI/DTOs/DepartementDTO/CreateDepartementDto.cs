using System.ComponentModel.DataAnnotations;

namespace revesionAPI.DTOs.DepartementDTO
{
    public class CreateDepartementDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
