using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoAPI.Models
{
    public class Todo
    {
        [Key]
        public int TodoId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; } = string.Empty;

        public string ? Description { get; set; }

        public DateTime? Duedate { get; set; }

        [Required]
        [MaxLength(20)]
        public string Priority { get; set; } = "Medium";

        public bool Status { get; set; } = false;

        public DateTime Createdate { get; set; } = DateTime.Now;

        public DateTime? Updateddate { get; set; }

        [ForeignKey("User")]
        public int Userid { get; set; }

        public User? User { get; set; }

    }
}
