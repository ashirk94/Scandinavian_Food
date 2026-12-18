using Microsoft.AspNetCore.Identity;

namespace Scandinavian_Food.Models.DataLayer
{
    public static class IdentitySetup
    {
        /// <summary>Password rules shared by the app and the tests.</summary>
        public static void ConfigurePasswordRules(IdentityOptions options)
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 5;
            options.Password.RequireLowercase = true;
            options.Password.RequiredUniqueChars = 0;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
        }
    }
}
