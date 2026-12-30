using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace revesionAPI.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public string ? Description { get; set; }
        [JsonIgnore]
        public ICollection<Staff> Staffs { get; set; } = new List<Staff>();
    }
}
