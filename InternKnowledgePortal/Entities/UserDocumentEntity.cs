using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternKnowledgePortal.Entities
{
    public class UserDocumentEntity
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid IdUser { get; set; }
        [ForeignKey(nameof(IdUser))]
        public UserEntity User { get; set; } = null!;

        [Required]
        public Guid IdDocument { get; set; }
        [ForeignKey(nameof(IdDocument))]
        public DocumentEntity Document { get; set; } = null!;

        [Required]
        public bool IsFavorite { get; set; }

    }
}
