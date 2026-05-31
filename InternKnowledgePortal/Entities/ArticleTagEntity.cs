using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternKnowledgePortal.Entities
{
    public class ArticleTagEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdArticle { get; set; }
        [ForeignKey(nameof(IdArticle))]
        public ArticleEntity Article { get; set; } = null!;

        [Required]
        public Guid IdTag { get; set; }
        [ForeignKey(nameof(IdTag))]
        public TagEntity Tag { get; set; } = null!;
    }
}
