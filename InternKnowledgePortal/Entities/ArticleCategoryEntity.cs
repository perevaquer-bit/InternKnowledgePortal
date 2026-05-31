using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternKnowledgePortal.Entities
{
    public class ArticleCategoryEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdArticle { get; set; }
        [ForeignKey(nameof(IdArticle))]
        public ArticleEntity Article { get; set; } = null!;

        [Required]
        public Guid IdCategory { get; set; }
        [ForeignKey(nameof(IdCategory))]
        public CategoryEntity Category { get; set; } = null!;

    }
}
