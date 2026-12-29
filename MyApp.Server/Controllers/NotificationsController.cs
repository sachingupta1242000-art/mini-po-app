using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;

namespace MyApp.Server.Controllers;

// Header ki bell. Har user ko sirf apni notifications milti hain.
[Authorize(Roles = Roles.Admin + "," + Roles.User)]
[ApiController]
[Route("api/notifications")]
public class NotificationsController(AppDbContext db) : ControllerBase
{
    private const int MaxItems = 20;

    private IQueryable<Notification> MyNotifications
    {
        get
        {
            var userId = User.GetUserId();
            return db.Notifications.Where(n => n.RecipientId == userId);
        }
    }

    // GET api/notifications : nayi 20, aur kitni padhi nahi hain
    [HttpGet]
    public async Task<NotificationListDto> GetLatest()
    {
        // Admin ne is user ki bell band rakhi hai
        if (!User.HasClaim(ClaimsPrincipalExtensions.ReceivesNotificationsClaim, bool.TrueString))
            return new NotificationListDto(0, []);

        // Access wapas le liya gaya ho to purani notification se bhi PO na dikhe
        var visibleIds = db.VisibleOrders(User).Select(p => p.Id);
        var mine = MyNotifications.Where(n => visibleIds.Contains(n.PurchaseOrderId));

        var unread = await mine.CountAsync(n => !n.IsRead);
        var items = await mine.AsNoTracking().OrderByDescending(n => n.Id).Take(MaxItems).ToListAsync();

        var orderIds = items.Select(n => n.PurchaseOrderId).Distinct().ToList();
        var orders = (await db.PurchaseOrders.AsNoTracking()
                .Where(p => orderIds.Contains(p.Id))
                .Include(p => p.Lines).Include(p => p.Approvals)
                .ToListAsync())
            .ToDictionary(p => p.Id);

        var supplierIds = orders.Values.Select(p => p.SupplierId).Distinct().ToList();
        var suppliers = (await db.Suppliers
                .Where(s => supplierIds.Contains(s.Id)).Select(s => new { s.Id, s.Name }).ToListAsync())
            .ToDictionary(s => s.Id, s => s.Name);

        var userIds = items.Select(n => n.ActorId)
            .Concat(orders.Values.Select(p => p.OwnerId))
            .Concat(orders.Values.SelectMany(p => p.Approvals).Select(a => a.ApproverId))
            .Distinct().ToList();
        var names = (await db.Users
                .Where(u => userIds.Contains(u.Id)).Select(u => new { u.Id, u.FullName }).ToListAsync())
            .ToDictionary(u => u.Id, u => u.FullName);

        return new NotificationListDto(unread, items
            // Isi beech PO delete ho gaya ho to chhod do
            .Where(n => orders.ContainsKey(n.PurchaseOrderId))
            .Select(n => new NotificationDto(
                n.Id, n.Event, n.Message, n.Reason, names[n.ActorId], n.CreatedAt.AsUtc(), n.IsRead,
                ToDto(orders[n.PurchaseOrderId], suppliers, names)))
            .ToList());
    }

    // POST api/notifications/read?upTo=25 : jo dikh chuki hain sirf wahi, beech mein aayi nayi nahi
    [HttpPost("read")]
    public async Task<IActionResult> MarkRead(int upTo)
    {
        var unread = await MyNotifications.Where(n => n.Id <= upTo && !n.IsRead).ToListAsync();
        foreach (var notification in unread) notification.IsRead = true;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/notifications?upTo=25
    [HttpDelete]
    public async Task<IActionResult> Clear(int upTo)
    {
        await MyNotifications.Where(n => n.Id <= upTo).ExecuteDeleteAsync();
        return NoContent();
    }

    private static NotificationOrderDto ToDto(
        PurchaseOrder order, Dictionary<int, string> suppliers, Dictionary<int, string> names) =>
        new(order.Id, PurchaseOrder.DisplayCode(order.Code, order.Number), order.Date,
            suppliers[order.SupplierId], order.Total, order.Lines.Count, order.Status,
            names[order.OwnerId], order.CreatedAt.AsUtc(),
            order.Approvals.Where(a => a.DecidedAt is not null).OrderBy(a => a.Step)
                .Select(a => new NotificationDecisionDto(names[a.ApproverId], a.Status, a.DecidedAt!.Value.AsUtc()))
                .ToList());
}
