using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternKnowledgePortal.Entities
{
    public class DocumentTagEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdDocument { get; set; }
        [ForeignKey(nameof(IdDocument))]
        public DocumentEntity Document { get; set; } = null!;

        [Required]
        public Guid IdTag { get; set; }
        [ForeignKey(nameof(IdTag))]
        public TagEntity Tag { get; set; } = null!;

    }
}
