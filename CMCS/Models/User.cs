using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public enum Role { Lecturer, Coordinator, Manager }
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public Role Role { get; set; }
    }
}
