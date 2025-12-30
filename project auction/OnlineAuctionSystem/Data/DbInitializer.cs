using Microsoft.AspNetCore.Identity;
using OnlineAuctionSystem.Models;

namespace OnlineAuctionSystem.Data
{
    /// <summary>
    /// DbInitializer class seeds the database with initial data
    /// This includes default admin user, roles, and sample categories
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Initialize the database with seed data
        /// </summary>
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is created
            context.Database.EnsureCreated();

            // Create roles if they don't exist
            await CreateRoles(roleManager);

            // Create default admin user
            await CreateAdminUser(userManager);

            // Seed default categories
            await SeedCategories(context);
        }

        /// <summary>
        /// Create Admin and User roles
        /// </summary>
        private static async Task CreateRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "User" };

            foreach (var roleName in roleNames)
            {
                // Check if role exists
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    // Create the role
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        /// <summary>
        /// Create default admin user
        /// Email: admin@auction.com
        /// Password: Admin@123
        /// </summary>
        private static async Task CreateAdminUser(UserManager<ApplicationUser> userManager)
        {
            // Check if admin user already exists
            var adminUser = await userManager.FindByEmailAsync("admin@auction.com");

            if (adminUser == null)
            {
                // Create new admin user
                var admin = new ApplicationUser
                {
                    UserName = "admin@auction.com",
                    Email = "admin@auction.com",
                    Name = "System Administrator",
                    EmailConfirmed = true
                };

                // Create user with password
                var result = await userManager.CreateAsync(admin, "Admin@123");

                if (result.Succeeded)
                {
                    // Assign Admin role
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }

        /// <summary>
        /// Seed default categories for auction items
        /// </summary>
        private static async Task SeedCategories(ApplicationDbContext context)
        {
            // Check if categories already exist
            if (context.Categories.Any())
            {
                return; // Database has been seeded
            }

            // Create default categories
            var categories = new Category[]
            {
                new Category { CategoryName = "Electronics" },
                new Category { CategoryName = "Furniture" },
                new Category { CategoryName = "Books" },
                new Category { CategoryName = "Vehicles" },
                new Category { CategoryName = "Clothing" },
                new Category { CategoryName = "Jewelry" },
                new Category { CategoryName = "Art & Collectibles" },
                new Category { CategoryName = "Sports Equipment" },
                new Category { CategoryName = "Home & Garden" },
                new Category { CategoryName = "Others" }
            };

            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
        }
    }
}
