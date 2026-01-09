using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UsersModelBridge
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MinLength(5)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [MinLength(11)]
        public string Contact { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public IFormFile Image { get; set; }
        public string? Status { get; set; }
    }
}
