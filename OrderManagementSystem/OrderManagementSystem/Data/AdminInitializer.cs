
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;

namespace OrderManagementSystem.Data
{
    public static class AdminInitializer
    {
        public static async Task InitializeAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            const string adminRole = "Admin";

            // Create the role if it does not exist.
            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(adminRole));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Failed to create Admin role.");
                }
            }

            // Do not create another administrator if one exists.
            var administrators =
                await userManager.GetUsersInRoleAsync(adminRole);

            if (administrators.Count > 0)
            {
                return;
            }

            var email = app.Configuration["InitialAdmin:Email"]?.Trim();
            var password = app.Configuration["InitialAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException(
                    "InitialAdmin:Email must be configured.");
            }

            var adminUser = await userManager.FindByEmailAsync(email);

            // Create an account only if it does not already exist.
            if (adminUser == null)
            {
                if (string.IsNullOrWhiteSpace(password))
                {
                    throw new InvalidOperationException(
                        "InitialAdmin:Password must be configured " +
                        "to create a new administrator account.");
                }

                adminUser = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult =
                    await userManager.CreateAsync(adminUser, password);

                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ",
                        createResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to create administrator: {errors}");
                }
            }
            else if (!adminUser.EmailConfirmed)
            {
                throw new InvalidOperationException(
                    "The existing administrator account " +
                    "must have a confirmed email.");
            }

            // Assign the Admin role to the account.
            var roleResult = await userManager.AddToRoleAsync(
                adminUser, adminRole);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Failed to assign Admin role.");
            }
        }
    }
}
