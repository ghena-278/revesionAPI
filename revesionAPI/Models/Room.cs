using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace revesionAPI.Models
{
    [Index(nameof(RoomNumber),IsUnique =true)]
    public class Room
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        [MaxLength(50)]
        public string Type { get; set; }
        [JsonIgnore]
        public Guest Guest { get; set; }

    }
}
