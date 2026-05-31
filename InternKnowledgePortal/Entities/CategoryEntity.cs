using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InternKnowledgePortal.Entities
{

    [Index(nameof(Name), IsUnique = true)]
    public class CategoryEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        // Propietats de navegació (relacions)
        public ICollection<DocumentCategoryEntity> DocumentCategories { get; set; } = new List<DocumentCategoryEntity>();
        public ICollection<ArticleCategoryEntity> ArticleCategories { get; set; } = new List<ArticleCategoryEntity>();

    }
}
