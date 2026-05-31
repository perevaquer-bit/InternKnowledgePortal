using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InternKnowledgePortal.Entities
{

    [Index(nameof(Name), IsUnique = true)]
    public class TagEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        // Propietats de navegació (relacions)
        public ICollection<DocumentTagEntity> DocumentTags { get; set; } = new List<DocumentTagEntity>();
        public ICollection<ArticleTagEntity> ArticleTags { get; set; } = new List<ArticleTagEntity>();

    }
}
