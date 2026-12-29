using System.Security.Claims;
using MyApp.Server.Models;

namespace MyApp.Server.Data;

public static class OrderVisibility
{
    // Kaun se PO dikhenge: access ke hisaab se, aur jis par user approver hai wo hamesha.
    // PO page aur bell dono yahi use karte hain. Company ka filter AppDbContext khud lagata hai.
    public static IQueryable<PurchaseOrder> VisibleOrders(this AppDbContext db, ClaimsPrincipal user)
    {
        var userId = user.GetUserId();
        return user.GetPurchaseOrderAccess() switch
        {
            PurchaseOrderAccess.All => db.PurchaseOrders,
            PurchaseOrderAccess.Own => db.PurchaseOrders.Where(p =>
                p.OwnerId == userId || p.Approvals.Any(a => a.ApproverId == userId)),
            _ => db.PurchaseOrders.Where(p => p.Approvals.Any(a => a.ApproverId == userId))
        };
    }

    // Database se aaye time par UTC ka nishaan nahi hota. Iske bina browser galat ghanta dikhata.
    public static DateTime AsUtc(this DateTime time) => DateTime.SpecifyKind(time, DateTimeKind.Utc);
}
