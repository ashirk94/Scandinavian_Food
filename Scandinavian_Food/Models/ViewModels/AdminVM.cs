using Microsoft.AspNetCore.Identity;
using Scandinavian_Food.Models.DomainModels;
using System.Collections.Generic;

namespace Scandinavian_Food.Models.ViewModels
{
    public class AdminVM
    {
        public IEnumerable<AppUser> Users { get; set; }
        public IEnumerable<IdentityRole> Roles { get; set; }
    }
}
