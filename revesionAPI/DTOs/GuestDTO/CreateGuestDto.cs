using revesionAPI.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using revesionAPI.DTOs.RoomDTO;

namespace revesionAPI.DTOs.GuestDTO
{
    public class CreateGuestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public ICollection<int>staffIds { get; set; } = new List<int>();
        public GetRoomDto? Room { get; set; }

    }
}
