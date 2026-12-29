using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Models;

namespace MyApp.Server.Data;

// PO par kuch hone par sahi logon ke liye notification banata hai.
// Save karna caller ka kaam hai, isliye PO aur notification ek saath save hote hain.
public class OrderNotifications(AppDbContext db)
{
    // Indian format: 1,00,000.00
    private static readonly NumberFormatInfo Rupees = new() { NumberGroupSizes = [3, 2] };

    public async Task Add(PurchaseOrder order, NotificationEvent type, int actorId, string? reason = null)
    {
        var message = await BuildMessage(order, type, actorId, reason);

        foreach (var recipientId in await Recipients(order, type, actorId))
        {
            db.Notifications.Add(new Notification
            {
                CompanyId = order.CompanyId,
                RecipientId = recipientId,
                PurchaseOrder = order,
                Event = type,
                ActorId = actorId,
                Message = message,
                Reason = reason,
                // Apna kiya hua kaam list mein dikhta hai, par bell par ginti nahi badhata
                IsRead = recipientId == actorId && type != NotificationEvent.Submitted,
                CreatedAt = DateTime.UtcNow
            });
        }
    }

    // Submitted: sirf wo approver jiski baari hai.
    // Baaki: PO banane wala, Admin, aur jinhe saare PO dikhte hain.
    private async Task<List<int>> Recipients(PurchaseOrder order, NotificationEvent type, int actorId)
    {
        if (type == NotificationEvent.Submitted) return [order.CurrentApproverId!.Value];

        var ids = await db.Users
            .Where(u => u.CompanyId == order.CompanyId && u.IsActive &&
                        (u.Id == order.OwnerId || u.Id == actorId || u.Role == Roles.Admin ||
                         u.PurchaseOrderAccess == PurchaseOrderAccess.All))
            .Select(u => u.Id)
            .ToListAsync();
        return ids;
    }

    private async Task<string?> BuildMessage(PurchaseOrder order, NotificationEvent type, int actorId, string? reason)
    {
        var template = await db.NotificationTemplates
            .Where(t => t.Event == type).Select(t => t.Text).FirstOrDefaultAsync();
        if (template is null) return null;

        var supplier = await db.Suppliers
            .Where(s => s.Id == order.SupplierId).Select(s => s.Name).FirstOrDefaultAsync();

        return MessageTemplate.Fill(template, new Dictionary<string, string>
        {
            ["poNumber"] = PurchaseOrder.DisplayCode(order.Code, order.Number),
            ["user"] = await FullName(actorId),
            ["createdBy"] = await FullName(order.OwnerId),
            ["supplier"] = supplier ?? "",
            ["total"] = "₹" + order.Total.ToString("N2", Rupees),
            ["date"] = order.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            ["reason"] = reason ?? ""
        });
    }

    private async Task<string> FullName(int userId) =>
        await db.Users.Where(u => u.Id == userId).Select(u => u.FullName).FirstOrDefaultAsync() ?? "";
}
