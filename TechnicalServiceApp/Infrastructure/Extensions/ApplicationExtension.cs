using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechnicalServiceApp.Repositories;

namespace TechnicalServiceApp.Infrastructure.Extensions
{
    public static class ApplicationExtension
    {
        public static void ConfigureAndCheckMigration(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<RepositoryContext>();
            
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }
        }

        public static async void ConfigureDefaultAdminUser(this IApplicationBuilder app)
        {
            const string adminEmail = "admin@techserv.com";
            const string adminPassword = "Admin123!";

            using var scope = app.ApplicationServices.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure roles exist
            string[] roles = { "Customer", "Operator", "ServicePersonnel", "Manager", "Admin" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create admin user if not exists
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create sample users for testing
            await CreateSampleUsers(userManager);
        }

        private static async Task CreateSampleUsers(UserManager<IdentityUser> userManager)
        {
            // Sample Customer
            var customerEmail = "customer@test.com";
            if (await userManager.FindByEmailAsync(customerEmail) == null)
            {
                var customer = new IdentityUser
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    EmailConfirmed = true,
                    PhoneNumber = "+90 555 123 4567"
                };

                var result = await userManager.CreateAsync(customer, "Customer123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(customer, "Customer");
                }
            }

            // Sample Operator
            var operatorEmail = "operator@techserv.com";
            if (await userManager.FindByEmailAsync(operatorEmail) == null)
            {
                var operatorUser = new IdentityUser
                {
                    UserName = operatorEmail,
                    Email = operatorEmail,
                    EmailConfirmed = true,
                    PhoneNumber = "+90 555 234 5678"
                };

                var result = await userManager.CreateAsync(operatorUser, "Operator123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(operatorUser, "Operator");
                }
            }

            // Sample Service Personnel
            var technicianEmail = "technician@techserv.com";
            if (await userManager.FindByEmailAsync(technicianEmail) == null)
            {
                var technician = new IdentityUser
                {
                    UserName = technicianEmail,
                    Email = technicianEmail,
                    EmailConfirmed = true,
                    PhoneNumber = "+90 555 345 6789"
                };

                var result = await userManager.CreateAsync(technician, "Technician123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(technician, "ServicePersonnel");
                }
            }

            // Sample Manager
            var managerEmail = "manager@techserv.com";
            if (await userManager.FindByEmailAsync(managerEmail) == null)
            {
                var manager = new IdentityUser
                {
                    UserName = managerEmail,
                    Email = managerEmail,
                    EmailConfirmed = true,
                    PhoneNumber = "+90 555 456 7890"
                };

                var result = await userManager.CreateAsync(manager, "Manager123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(manager, "Manager");
                }
            }
        }

        public static void ConfigureLocalization(this IApplicationBuilder app)
        {
            // Türkçe lokalizasyon ayarları burada yapılabilir
        }
    }
} 