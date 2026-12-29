using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Models;

namespace MyApp.Server.Security;

// Har request par chalta hai, isliye Admin ka kiya hua badlav turant lagta hai
public static class LoginCheck
{
    public static async Task Validate(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal!;
        var userId = principal.GetUserId();
        var companyId = principal.GetCompanyId();
        var role = principal.FindFirstValue(ClaimTypes.Role);
        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();

        // User aur company Active hain, role aur company wahi hain? Warna turant logout.
        var user = await db.Users
            .Where(u => u.Id == userId && u.IsActive && u.Role == role && u.CompanyId == companyId &&
                        (u.Role == Roles.SuperAdmin || u.Company!.IsActive))
            .Select(u => new
            {
                u.SupplierAccess, u.CanUseItems, u.PurchaseOrderAccess, u.ReceivesNotifications,
                u.CanManageApprovals, u.CanManageSeries, u.CanManageNotifications
            })
            .FirstOrDefaultAsync();

        if (user is null)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
            return;
        }

        var identity = (ClaimsIdentity)principal.Identity!;
        SetClaim(identity, ClaimsPrincipalExtensions.SupplierAccessClaim, SuppliersFor(role, user.SupplierAccess).ToString());
        SetClaim(identity, ClaimsPrincipalExtensions.ItemsClaim, IsAllowed(role, user.CanUseItems).ToString());
        SetClaim(identity, ClaimsPrincipalExtensions.PurchaseOrderAccessClaim, PurchaseOrdersFor(role, user.PurchaseOrderAccess).ToString());
        SetClaim(identity, ClaimsPrincipalExtensions.ReceivesNotificationsClaim, IsAllowed(role, user.ReceivesNotifications).ToString());
        SetClaim(identity, ClaimsPrincipalExtensions.ManageApprovalsClaim, IsAllowed(role, user.CanManageApprovals).ToString());
        SetClaim(identity, ClaimsPrincipalExtensions.ManageSeriesClaim, IsAllowed(role, user.CanManageSeries).ToString());
        SetClaim(identity, ClaimsPrincipalExtensions.ManageNotificationsClaim, IsAllowed(role, user.CanManageNotifications).ToString());
    }

    // Admin ko hamesha poora access, Super Admin ko company ka data kabhi nahi
    public static SupplierAccess SuppliersFor(string? role, SupplierAccess chosen) => role switch
    {
        Roles.Admin => SupplierAccess.All,
        Roles.User => chosen,
        _ => SupplierAccess.None
    };

    public static PurchaseOrderAccess PurchaseOrdersFor(string? role, PurchaseOrderAccess chosen) => role switch
    {
        Roles.Admin => PurchaseOrderAccess.All,
        Roles.User => chosen,
        _ => PurchaseOrderAccess.None
    };

    // On/off wale access: Items, bell aur Settings ke tabs
    public static bool IsAllowed(string? role, bool chosen) =>
        role == Roles.Admin || (role == Roles.User && chosen);

    private static void SetClaim(ClaimsIdentity identity, string type, string value)
    {
        foreach (var old in identity.FindAll(type).ToList()) identity.RemoveClaim(old);
        identity.AddClaim(new Claim(type, value));
    }
}
