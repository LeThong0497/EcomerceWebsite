using System.ComponentModel.DataAnnotations;

namespace Ecommmerce.Domain.Entities
{
    public class Category
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string CategoryName { get; set; } = default!;

        public DateTime CreatedDate
        {
            get
            {
                return CreatedDate;
            }
            set
            {
                CreatedDate = DateTime.Now;
            }
        }

        public Guid CreatedBy { get; set; }

        public string Description { get; set; } = default!;
    }
}
