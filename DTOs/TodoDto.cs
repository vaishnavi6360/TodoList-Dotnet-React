using System.ComponentModel.DataAnnotations;
using TodoAPI.Models;

namespace TodoAPI.DTOs
{
    public class TodoDto
    {
        [Required]
        [MaxLength(50)]
        public string Title { get; set; } = string.Empty;

        public string ? Description { get; set; }

        public DateTime ? Duedate { get; set; }

        [Required]
        public string Priority { get; set; } = "Medium";

        public int Userid { get; set; }

}
}
