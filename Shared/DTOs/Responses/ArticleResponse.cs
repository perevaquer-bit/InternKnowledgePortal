namespace Shared.DTOs.Responses
{
    public class ArticleResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdated { get; set; }
        public string AuthorAlias { get; set; } = string.Empty;
        public Guid AuthorId { get; set; }
        public bool IsFavorite { get; set; }
        public List<string> Categories { get; set; } = new();
        public List<string> Tags { get; set; } = new();
    }
}
