using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using InternKnowledgePortal.Entities.Enums;

namespace InternKnowledgePortal.Entities
{

    [Index(nameof(Alias), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(PasswordHash), IsUnique = true)]
    public class UserEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Alias { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public UserRoleEnum Role { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        // Propietats de navegació (relacions)
        public ICollection<UserDocumentEntity> UserDocuments { get; set; } = new List<UserDocumentEntity>();
        public ICollection<UserArticleEntity> UserArticles { get; set; } = new List<UserArticleEntity>();
        public ICollection<ArticleEntity> CreatedArticles { get; set; } = new List<ArticleEntity>();
        public ICollection<DocumentEntity> UploadedDocuments { get; set; } = new List<DocumentEntity>();

    }
}
