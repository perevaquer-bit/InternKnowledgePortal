namespace Shared.DTOs.Responses
{
    public class DocumentResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public int FileSizeBytes { get; set; }
        public DateTime UploadDate { get; set; }
        public string UploaderAlias { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
        public List<string> Categories { get; set; } = new();
        public List<string> Tags { get; set; } = new();
    }
}
