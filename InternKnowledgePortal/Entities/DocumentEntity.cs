using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InternKnowledgePortal.Entities
{

    [Index(nameof(Title), IsUnique = true)]
    public class DocumentEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ContentType { get; set; } = string.Empty;

        [Required]
        public int FileSizeBytes { get; set; }

        [Required]
        public byte[] FileData { get; set; } = Array.Empty<byte>();

        [Required]
        public DateTime UploadDate { get; set; }

        [Required]
        public Guid UploaderId { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey(nameof(UploaderId))]
        public UserEntity Uploader { get; set; } = null!;

        // Propietats de navegació (relacions)
        public ICollection<DocumentCategoryEntity> DocumentCategories { get; set; } = new List<DocumentCategoryEntity>();
        public ICollection<DocumentTagEntity> DocumentTags { get; set; } = new List<DocumentTagEntity>();
        public ICollection<UserDocumentEntity> UserDocuments { get; set; } = new List<UserDocumentEntity>();

    }
}
