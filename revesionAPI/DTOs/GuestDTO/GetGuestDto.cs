using revesionAPI.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace revesionAPI.DTOs.GuestDTO
{
    public class GetGuestDto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [ForeignKey(nameof(RoomId))]
        public Room Room { get; set; }
        public int? RoomId { get; set; }
        public string RoomNumber { get; set; }
    }
}
