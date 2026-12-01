using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();


builder.Services.AddDefaultIdentity<IdentityUser>(
    options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

await AdminInitializer.InitializeAsync(app);


app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments(
        "/Identity/Account/Register",
        StringComparison.OrdinalIgnoreCase))
    {
        context.Response.StatusCode =
            StatusCodes.Status404NotFound;

        return;
    }

    await next();
});


using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    const string adminRole = "Admin";

    var adminEmail = app.Configuration["InitialAdmin:Email"];

    if (string.IsNullOrWhiteSpace(adminEmail))
    {
        throw new InvalidOperationException(
            "Configure InitialAdmin:Email before starting.");
    }

    // Create the Admin role if it does not exist.
    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        var result = await roleManager.CreateAsync(
            new IdentityRole(adminRole));

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not create the Admin role.");
        }
    }


    // Disable public registration through the default Identity UI.
    app.Use(async (context, next) =>
    {
        var path = context.Request.Path.Value?.TrimEnd('/');

        if (string.Equals(
            path,
            "/Identity/Account/Register",
            StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode =
                StatusCodes.Status404NotFound;

            return;
        }

        await next();
    });


    // Find the existing administrator account.
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        throw new InvalidOperationException(
            "The configured administrator account was not found.");
    }

    // Assign the Admin role only to this account.
    if (!await userManager.IsInRoleAsync(adminUser, adminRole))
    {
        var result = await userManager.AddToRoleAsync(
            adminUser, adminRole);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not assign the Admin role.");
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
