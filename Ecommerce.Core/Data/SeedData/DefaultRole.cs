using Ecommmerce.Common.Enums;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace Ecommerce.DataAccessor.Data.SeedData
{
    public static class DefaultRole
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
        {
            await roleManager.CreateAsync(new IdentityRole(nameof(RoleEnum.Admin)));
            await roleManager.CreateAsync(new IdentityRole(nameof(RoleEnum.User)));
        }
    }
}
