using System.ComponentModel.DataAnnotations;

namespace revesionAPI.DTOs.RoomDTO
{
    public class GetRoomDto
    {
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        [MaxLength(5)]
        public string Type { get; set; }
    }
}
