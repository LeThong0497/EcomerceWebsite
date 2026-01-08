using Ecommmerce.Common.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Ecommmerce.Domain.Entities
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(maximumLength: 30)]
        public string FirstName { get; set; } = default!;

        [StringLength(maximumLength: 10)]
        public string LastName { get; set; } = default!;

        public DateTime DateOfBirth { get; set; }

        [MaxLength(1)]
        public GenderEnum Gender { get; set; }

        [DefaultValue(false)]
        public bool IsDisable { get; set; }

        public string RoleType { get; set; } = default!;
    }
}
