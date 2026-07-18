using System.ComponentModel.DataAnnotations;

namespace TodoAPI.DTOs
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(20)]
        public string Name { get; set; }= string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password {  get; set; } = string.Empty;
    }
}
