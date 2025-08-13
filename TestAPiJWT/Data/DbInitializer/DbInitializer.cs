using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestAPiJWT.Data;
using TestAPiJWT.Helpers;
using TestAPiJWT.Models;

namespace DALProject.DbInitializer
{
    public class DbInitializer(UserManager<AppUser> _userManager,
            RoleManager<IdentityRole> _roleManager,
            ApplicationDbContext _dbContext) : IDbInitializer
    {


        public void Initialize()
        {
            // 1. Apply Any Pending Migrations
            try
            {
                if (_dbContext.Database.GetPendingMigrations().Count() > 0)
                {
                    _dbContext.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
            }

            // 2. Create Roles if they are not created

            if (!_roleManager.RoleExistsAsync(Roles.Admin.ToString()).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(Roles.Admin.ToString())).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(Roles.User.ToString())).GetAwaiter().GetResult();


                // 3. If there were no roles, Create Default Admin User
                _userManager.CreateAsync(new AppUser
                {
                    UserName= "admin",
                    FirstName = "Admin",
                    LastName = "Admin",
                    Email = "admin@MageHubProject.com",
					DateOfBirth = new DateOnly(2004,2,18),
				}, "Admin#123").GetAwaiter().GetResult();

                AppUser user = _dbContext.Set<AppUser>().FirstOrDefault(u => u.Email == "admin@MageHubProject.com");
                _userManager.AddToRoleAsync(user, Roles.Admin.ToString()).GetAwaiter().GetResult();
            }

            return;
        }
    }
}
