using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternKnowledgePortal.Entities
{
    public class UserArticleEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdUser { get; set; }
        [ForeignKey(nameof(IdUser))]
        public UserEntity User { get; set; } = null!;

        [Required]
        public Guid IdArticle { get; set; }
        [ForeignKey(nameof(IdArticle))]
        public ArticleEntity Article { get; set; } = null!;

        [Required]
        public bool IsFavorite { get; set; }

    }
}
