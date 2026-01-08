using Ecommerce.DataAccessor.Data.IdentityModel;
using Ecommmerce.Common.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.DataAccessor.Data.SeedData
{
    public static class DefaultUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {

            if (!userManager.Users.Any())
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin",
                    FirstName = "Admin",
                    LastName = "",
                    Gender = GenderEnum.Male,
                    DateOfBirth = new DateTime(1990, 1, 1),
                    RoleType = nameof(RoleEnum.Admin),
                };
               
                await userManager.CreateAsync(admin, "admin");
            }

        }
    }
}
