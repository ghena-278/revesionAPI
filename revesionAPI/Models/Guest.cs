using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace revesionAPI.Models
{
    public class Guest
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
        public int ? RoomId { get; set; }
        public ICollection<Staff> Staffs { get; set; }= new List<Staff>();
    }
}
