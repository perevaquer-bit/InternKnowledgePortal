using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Requests
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(50)]
        public string Alias { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}
