using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using SystemManagementSystem.Features.Categories;
using SystemManagementSystem.Features.Customers;
using SystemManagementSystem.Features.Dashboard;
using SystemManagementSystem.Features.Inventory;
using SystemManagementSystem.Features.Invoices;
using SystemManagementSystem.Features.Products;
using SystemManagementSystem.Features.Suppliers;
using SystemManagementSystem.Features.Identity;
using SystemManagementSystem.Features.Payments;
using SystemManagementSystem.Features.Communication;
using SystemManagementSystem.Features.ProfileMedia;
using SystemManagementSystem.Models;
using SystemManagementSystem.DTO;
using SystemManagementSystem.Enums;
using DotNetEnv;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SalesManagementSystemContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
    options.User.RequireUniqueEmail = true;

    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 9;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<SalesManagementSystemContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddValidation();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));


builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToPage("/Index");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Account/Register");
    options.Conventions.AllowAnonymousToPage("/Account/ForgotPassword");
    options.Conventions.AllowAnonymousToPage("/Account/ResetPassword");
    options.Conventions.AllowAnonymousToPage("/Profile/ConfirmEmail");

    options.Conventions.AuthorizePage("/Dashboard");

    options.Conventions.AuthorizeFolder("/Categories", "PurchaseAccess");
    options.Conventions.AuthorizeFolder("/Suppliers", "PurchaseAccess");

    options.Conventions.AuthorizeFolder("/Products", "InventoryAccess");
    options.Conventions.AuthorizeFolder("/StockHistory", "InventoryAccess");
    options.Conventions.AuthorizeFolder("/SalesInvoices", "SalesAccess");
    options.Conventions.AuthorizeFolder("/SalesInvoiceItems", "SalesAccess");
    options.Conventions.AuthorizeFolder("/PurchaseInvoices", "PurchaseAccess");
    options.Conventions.AuthorizeFolder("/PurchaseInvoiceItems", "PurchaseAccess");
    options.Conventions.AuthorizeFolder("/Customers", "SalesAccess");
    options.Conventions.AuthorizeFolder("/Profile");

});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
    options.AddPolicy("InventoryAccess", policy =>
        policy.RequireRole("Admin", "SalesOperator", "PurchasingManager"));
    options.AddPolicy("SalesAccess", policy =>
        policy.RequireRole("Admin", "SalesOperator"));
    options.AddPolicy("PurchaseAccess", policy =>
        policy.RequireRole("Admin", "PurchasingManager"));
});

builder.Services
    .AddCategoryModule()
    .AddProductModule()
    .AddCustomerModule()
    .AddSupplierModule()
    .AddDashboardModule()
    .AddInventoryModule()
    .AddInvoiceModule()
    .AddPaymentModule()
    .AddCommunicationModule()
    .AddProfileImageModule()
    .AddIdentityModule();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<SalesManagementSystemContext>();
        await context.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = services.GetRequiredService<UserManager<User>>();

        string[] roles =
        {
            nameof(UserRole.Admin),
            nameof(UserRole.SalesOperator),
            nameof(UserRole.PurchasingManager)
        };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create the '{role}' role: {string.Join("; ", roleResult.Errors.Select(error => error.Code))}");
                }
            }
        }

        var adminEmail = builder.Configuration["SeedAdmin:Email"];
        var adminPassword = builder.Configuration["SeedAdmin:Password"];
        var adminUserName = builder.Configuration["SeedAdmin:UserName"] ?? adminEmail;
        var adminPhone = builder.Configuration["SeedAdmin:Phone"];
        var adminAddress = builder.Configuration["SeedAdmin:Address"];
        if (string.IsNullOrWhiteSpace(adminEmail) != string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new InvalidOperationException(
                "Configure both SeedAdmin:Email and SeedAdmin:Password to provision the bootstrap administrator.");
        }

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            if (string.IsNullOrWhiteSpace(adminPhone) || string.IsNullOrWhiteSpace(adminAddress))
            {
                throw new InvalidOperationException(
                    "Configure SeedAdmin:Phone and SeedAdmin:Address when provisioning a bootstrap administrator.");
            }

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser is null)
            {
                adminUser = new User
                {
                    UserName = adminUserName,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    Phone = adminPhone,
                    Address = adminAddress,
                    Role = UserRole.Admin
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create the configured bootstrap administrator: {string.Join("; ", result.Errors.Select(error => error.Code))}");
                }
            }

            if (adminUser.Role != UserRole.Admin)
            {
                adminUser.Role = UserRole.Admin;
                var updateResult = await userManager.UpdateAsync(adminUser);
                if (!updateResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not set the configured bootstrap administrator role: {string.Join("; ", updateResult.Errors.Select(error => error.Code))}");
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not assign the configured bootstrap administrator to the Admin role: {string.Join("; ", roleResult.Errors.Select(error => error.Code))}");
                }
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while seeding Identity roles and users.");
        throw;
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
