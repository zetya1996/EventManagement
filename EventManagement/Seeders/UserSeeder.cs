using EventManagement.Interfaces;
using EventManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace EventManagement.Seeders
{

    /// <summary>
    /// Imlementation of IDataSeeder<AppUser> create admin user
    /// </summary>
    public class UserSeeder : IDataSeeder<AppUser>
    {
        private ILogger<UserSeeder> logger;
        private UserManager<AppUser> userManager;
        public UserSeeder(ILogger<UserSeeder> logger, UserManager<AppUser> userManager)
        {
            this.logger = logger;
            this.userManager = userManager;
        }
        public async Task Seed()
        {

            var adminUser = "admin";
            var adminUserPW = "Jelszo123";
            var adminEmail = "info@eventmanagement.hu";
            if (userManager != null)
            {
                var user = await userManager.FindByNameAsync(adminUser);
                if (user == null)
                {
                    var results = await userManager.CreateAsync(new AppUser() { UserName = adminUser,Email=adminEmail }, adminUserPW);
                    if (results.Succeeded)
                    {
                        logger.Log(LogLevel.Information, "Admin user created");
                    }
                    else
                    {
                        foreach (var error in results.Errors)
                        {
                            logger.Log(LogLevel.Error, error.Description);
                        }

                        throw new Exception("Unable to seed users");

                    }
                }
            }
        }
    }
    
}
