using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternKnowledgePortal.Entities
{
    public class DocumentCategoryEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdDocument { get; set; }
        [ForeignKey(nameof(IdDocument))]
        public DocumentEntity Document { get; set; } = null!;

        [Required]
        public Guid IdCategory { get; set; }
        [ForeignKey(nameof(IdCategory))]
        public CategoryEntity Category { get; set; } = null!;

    }
}
