using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Models;
using MyApp.Server.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<UnitCatalog>();
builder.Services.AddScoped<OrderSeries>();
builder.Services.AddScoped<OrderNotifications>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Login cookie: JavaScript ise padh nahi sakta (HttpOnly), aur doosri website se nahi bheji jaati (SameSite)
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "MyApp.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Events.OnValidatePrincipal = LoginCheck.Validate;
        // Bell har 30 second mein khud poochti hai. Usse login ka time nahi badhna chahiye,
        // warna khula chhoda hua browser kabhi logout nahi hota.
        options.Events.OnCheckSlidingExpiration = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api/notifications")) context.ShouldRenew = false;
            return Task.CompletedTask;
        };
        // API hai, isliye login page par bhejne ki jagah 401 / 403 dete hain
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.Suppliers, policy => policy.RequireClaim(
        ClaimsPrincipalExtensions.SupplierAccessClaim, nameof(SupplierAccess.Own), nameof(SupplierAccess.All)))
    .AddPolicy(Policies.Items, policy => policy.RequireClaim(
        ClaimsPrincipalExtensions.ItemsClaim, bool.TrueString))
    .AddPolicy(Policies.PurchaseOrders, policy => policy.RequireClaim(
        ClaimsPrincipalExtensions.PurchaseOrderAccessClaim,
        nameof(PurchaseOrderAccess.Own), nameof(PurchaseOrderAccess.All)))
    .AddPolicy(Policies.ManageApprovals, policy => policy.RequireClaim(
        ClaimsPrincipalExtensions.ManageApprovalsClaim, bool.TrueString))
    .AddPolicy(Policies.ManageSeries, policy => policy.RequireClaim(
        ClaimsPrincipalExtensions.ManageSeriesClaim, bool.TrueString))
    .AddPolicy(Policies.ManageNotifications, policy => policy.RequireClaim(
        ClaimsPrincipalExtensions.ManageNotificationsClaim, bool.TrueString));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
