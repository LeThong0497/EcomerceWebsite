using System.ComponentModel.DataAnnotations;

namespace Ecommmerce.Domain.Entities
{
    public class Comment
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public int Rate { get; set; }

        [Required]
        public string Content { get; set; } = default!;

        [Required]
        public Guid CommentBy { get; set; } = default!;

        public DateTime Date { get; set; }

        public Guid ProductId { get; set; }

        public virtual Product Product { get; set; } = default!;

        public Comment()
        {
             
        }
    }
}
