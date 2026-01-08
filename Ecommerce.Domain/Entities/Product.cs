using System.ComponentModel.DataAnnotations;

namespace Ecommmerce.Domain.Entities
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = default!;

        public double Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate {
            get 
            { 
                return CreatedDate; 
            }
            set 
            { 
                CreatedDate = DateTime.UtcNow; 
            } 
        }

        public string Description { get; set; } = default!;

        public Guid CategoryId { get; set; }

        public virtual Category Category { get; set; } = default!;
        public virtual  ICollection<Comment> Comments { get; set; } = [];


    }
}
