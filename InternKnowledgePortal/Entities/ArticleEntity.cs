using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InternKnowledgePortal.Entities
{

    [Index(nameof(Title), IsUnique = true)]
    public class ArticleEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime LastUpdated { get; set; }

        [Required]
        public Guid AuthorId { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey(nameof(AuthorId))]
        public UserEntity Author { get; set; } = null!;

        // Propietats de navegació (relacions)
        public ICollection<ArticleCategoryEntity> ArticleCategories { get; set; } = new List<ArticleCategoryEntity>();
        public ICollection<ArticleTagEntity> ArticleTags { get; set; } = new List<ArticleTagEntity>();
        public ICollection<UserArticleEntity> UserArticles { get; set; } = new List<UserArticleEntity>();

    }
}
