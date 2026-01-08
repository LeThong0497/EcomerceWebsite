using Ecommmerce.Common.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DataAccessor.Data.IdentityModel
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        [StringLength(maximumLength: 30)]
        public string FirstName { get; set; } = default!;


        [StringLength(maximumLength: 10)]
        public string LastName { get; set; } = default!;

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(1)]
        public GenderEnum Gender { get; set; }

        [DefaultValue(false)]
        public bool IsDisable { get; set; }

        public string RoleType { get; set; } = default!;
    }
}
