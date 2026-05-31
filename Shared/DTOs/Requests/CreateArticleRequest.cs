using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Requests
{
    public class CreateArticleRequest
    {
        [Required]
        [MaxLength(50)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public List<string> Categories { get; set; } = new();
        public List<string> Tags { get; set; } = new();
    }
}
