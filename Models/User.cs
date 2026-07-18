using System.ComponentModel.DataAnnotations;

namespace TodoAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Email { get; set; }= string.Empty;

        [Required]
        public string PasswordHash {get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Todo> Todos { get; set; } = new List<Todo>();


    }
}
