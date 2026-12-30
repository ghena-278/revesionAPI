using revesionAPI.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace revesionAPI.DTOs.StaffDTO
{
    public class GetStaffDto
    {
        
            [Key]
            public int Id { get; set; }
            [Required]
            [MaxLength(100)]
            public string Name { get; set; }
            [Required]
            [EmailAddress]
            public string Email { get; set; }
            public string? Phone { get; set; }
            public Department Department { get; set; }
            public ICollection<Guest> Guests { get; set; } = new List<Guest>();

        }
    }


