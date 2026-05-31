using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Requests
{
    public class UpdateUserRoleRequest
    {
        [Required]
        public string Role { get; set; } = string.Empty;
    }
}
