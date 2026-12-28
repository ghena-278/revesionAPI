using System.ComponentModel.DataAnnotations;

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
        public ICollection<Staff> Staffs { get; set; } = new List<Staff>();
    }
}
