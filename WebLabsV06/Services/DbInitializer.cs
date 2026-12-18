using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebLabsV06.DAL.Data;
using WebLabsV06.DAL.Entities;

namespace WebLabsV06.Services
{
    public static class DbInitializer
    {
        public static async Task Seed(ApplicationDbContext context,
            UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles)
        {
            if (context.Database.GetMigrations().Any()) context.Database.Migrate();
            else context.Database.EnsureCreated();
            if (!context.Roles.Any())
                await roles.CreateAsync(new IdentityRole("admin"));
            if (!context.Users.Any())
            {
                var user = new ApplicationUser { Email = "user@mail.ru", UserName = "user@mail.ru" };
                await users.CreateAsync(user, "123456");
                var admin = new ApplicationUser { Email = "admin@mail.ru", UserName = "admin@mail.ru" };
                await users.CreateAsync(admin, "123456");
                await users.AddToRoleAsync(admin, "admin");
            }
        }
    }
}
