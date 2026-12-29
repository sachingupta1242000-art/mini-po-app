using System.Security.Claims;

namespace MyApp.Server.Models;

public static class ClaimsPrincipalExtensions
{
    public const string CompanyIdClaim = "CompanyId";
    public const string SupplierAccessClaim = "SupplierAccess";
    public const string ItemsClaim = "CanUseItems";
    public const string PurchaseOrderAccessClaim = "PurchaseOrderAccess";
    public const string ReceivesNotificationsClaim = "ReceivesNotifications";
    public const string ManageApprovalsClaim = "CanManageApprovals";
    public const string ManageSeriesClaim = "CanManageSeries";
    public const string ManageNotificationsClaim = "CanManageNotifications";

    // Login user ki Id cookie se nikalta hai. Login na ho to null.
    public static int? GetUserId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    // Login user ki company. Super Admin ke liye null.
    public static int? GetCompanyId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(CompanyIdClaim), out var id) ? id : null;

    public static SupplierAccess GetSupplierAccess(this ClaimsPrincipal principal) =>
        Enum.TryParse<SupplierAccess>(principal.FindFirstValue(SupplierAccessClaim), out var access)
            ? access
            : SupplierAccess.None;

    public static PurchaseOrderAccess GetPurchaseOrderAccess(this ClaimsPrincipal principal) =>
        Enum.TryParse<PurchaseOrderAccess>(principal.FindFirstValue(PurchaseOrderAccessClaim), out var access)
            ? access
            : PurchaseOrderAccess.None;
}
