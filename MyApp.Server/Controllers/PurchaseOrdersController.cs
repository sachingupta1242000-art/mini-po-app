using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;
using MyApp.Server.Security;

namespace MyApp.Server.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.User)]
[ApiController]
[Route("api/purchase-orders")]
public class PurchaseOrdersController(AppDbContext db, OrderSeries series) : ControllerBase
{
    // Kaun se PO dikhenge: access ke hisaab se, aur jis par user approver hai wo hamesha.
    // Company ka filter AppDbContext khud lagata hai.
    private IQueryable<PurchaseOrder> VisibleOrders
    {
        get
        {
            var userId = User.GetUserId();
            return User.GetPurchaseOrderAccess() switch
            {
                PurchaseOrderAccess.All => db.PurchaseOrders,
                PurchaseOrderAccess.Own => db.PurchaseOrders.Where(p =>
                    p.OwnerId == userId || p.Approvals.Any(a => a.ApproverId == userId)),
                _ => db.PurchaseOrders.Where(p => p.Approvals.Any(a => a.ApproverId == userId))
            };
        }
    }

    // Badalna, bhejna, wapas lena: Admin saare, User sirf apne banaye
    private IQueryable<PurchaseOrder> ManagedOrders
    {
        get
        {
            var userId = User.GetUserId();
            return User.IsInRole(Roles.Admin) ? db.PurchaseOrders : db.PurchaseOrders.Where(p => p.OwnerId == userId);
        }
    }

    private static bool IsOpen(PurchaseOrder order) =>
        order.Status is PurchaseOrderStatus.Draft or PurchaseOrderStatus.Rejected;

    // GET api/purchase-orders?search=tata&status=Draft&waitingForMe=true
    [HttpGet]
    public async Task<List<PurchaseOrderRowDto>> GetAll(string? search, PurchaseOrderStatus? status, bool waitingForMe)
    {
        var query = VisibleOrders.AsNoTracking();

        if (status is not null) query = query.Where(p => p.Status == status);

        if (waitingForMe)
        {
            var userId = User.GetUserId();
            query = query.Where(p => p.CurrentApproverId == userId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            // Purane PO mein Code nahi hai, unke liye "PO-0012" ya "12" se number nikalte hain
            var digits = text.StartsWith("PO-", StringComparison.OrdinalIgnoreCase) ? text[3..] : text;
            var number = int.TryParse(digits, out var parsed) ? parsed : 0;
            query = query.Where(p =>
                (p.Code != null && p.Code.Contains(text)) || (p.Code == null && p.Number == number) ||
                db.Suppliers.Any(s => s.Id == p.SupplierId && s.Name.Contains(text)));
        }

        var me = User.GetUserId();
        var isAdmin = User.IsInRole(Roles.Admin);
        var canCreate = User.GetPurchaseOrderAccess() != PurchaseOrderAccess.None;

        return await query
            .OrderByDescending(p => p.Id)
            .Select(p => new PurchaseOrderRowDto(
                p.Id, PurchaseOrder.DisplayCode(p.Code, p.Number), p.Date,
                db.Suppliers.Where(s => s.Id == p.SupplierId).Select(s => s.Name).FirstOrDefault(),
                db.Users.Where(u => u.Id == p.OwnerId).Select(u => u.FullName).FirstOrDefault(),
                p.Total, p.Status,
                db.Users.Where(u => u.Id == p.CurrentApproverId).Select(u => u.FullName).FirstOrDefault(),
                canCreate && (isAdmin || p.OwnerId == me) &&
                (p.Status == PurchaseOrderStatus.Draft || p.Status == PurchaseOrderStatus.Rejected),
                canCreate && (isAdmin || p.OwnerId == me) && p.Status == PurchaseOrderStatus.Submitted))
            .ToListAsync();
    }

    // GET api/purchase-orders/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PurchaseOrderDto>> GetById(int id)
    {
        var order = await VisibleOrders.AsNoTracking()
            .Include(p => p.Lines).Include(p => p.Approvals)
            .Where(p => p.Id == id).FirstOrDefaultAsync();
        if (order is null) return NotFound();

        var supplier = await db.Suppliers
            .Where(s => s.Id == order.SupplierId)
            .Select(s => new PurchaseOrderSupplierDto(s.Id, s.Name, s.Phone, s.GstNumber, s.City))
            .FirstOrDefaultAsync();

        var userIds = order.Approvals.Select(a => a.ApproverId).Append(order.OwnerId).ToList();
        var names = (await db.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FullName })
                .ToListAsync())
            .ToDictionary(u => u.Id, u => u.FullName);

        var userId = User.GetUserId();
        var canManage = User.GetPurchaseOrderAccess() != PurchaseOrderAccess.None &&
                        (User.IsInRole(Roles.Admin) || order.OwnerId == userId);

        return new PurchaseOrderDto(
            order.Id, PurchaseOrder.DisplayCode(order.Code, order.Number), order.Date, supplier!, names[order.OwnerId], order.Notes, order.Status,
            order.SubTotal, order.GstTotal, order.Total,
            order.Lines.OrderBy(l => l.Id).Select(l => new PurchaseOrderLineDto(
                l.ItemId, l.ItemCode, l.ItemName, l.Unit, l.Quantity, l.Rate, l.GstPercent, l.Amount, l.GstAmount)).ToList(),
            order.Approvals.OrderBy(a => a.Step).Select(a => new PurchaseOrderApprovalDto(
                a.Step, names[a.ApproverId], a.Status, a.Comment, AsUtc(a.DecidedAt))).ToList(),
            CanEdit: canManage && IsOpen(order),
            CanWithdraw: canManage && order.Status == PurchaseOrderStatus.Submitted,
            CanDecide: order.CurrentApproverId == userId);
    }

    // GET api/purchase-orders/options?orderId=5 : form ke dropdowns
    [Authorize(Policy = Policies.PurchaseOrders)]
    [HttpGet("options")]
    public async Task<PurchaseOrderOptionsDto> GetOptions(int? orderId)
    {
        var current = orderId is null
            ? null
            : await ManagedOrders.AsNoTracking().Include(p => p.Lines).Where(p => p.Id == orderId).FirstOrDefaultAsync();

        return new PurchaseOrderOptionsDto(
            await UsableSuppliers(current).OrderBy(s => s.Name).Select(s => new SupplierOptionDto(s.Id, s.Name)).ToListAsync(),
            await UsableItems(current).OrderBy(i => i.Name)
                .Select(i => new ItemOptionDto(i.Id, i.Code, i.Name, i.Unit, i.Rate, i.GstPercent)).ToListAsync());
    }

    // POST api/purchase-orders
    [Authorize(Policy = Policies.PurchaseOrders)]
    [HttpPost]
    public async Task<IActionResult> Create(SavePurchaseOrderDto dto)
    {
        var order = new PurchaseOrder
        {
            CompanyId = User.GetCompanyId()!.Value,
            OwnerId = User.GetUserId()!.Value,
            CreatedAt = DateTime.UtcNow
        };
        if (!await CopyValues(dto, order, null)) return BadRequest();

        await series.Assign(order);
        db.PurchaseOrders.Add(order);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, new { order.Id, Code = PurchaseOrder.DisplayCode(order.Code, order.Number) });
    }

    // PUT api/purchase-orders/5 : sirf Draft ya Rejected
    [Authorize(Policy = Policies.PurchaseOrders)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SavePurchaseOrderDto dto)
    {
        var order = await ManagedOrders
            .Include(p => p.Lines).Include(p => p.Approvals)
            .Where(p => p.Id == id).FirstOrDefaultAsync();
        if (order is null) return NotFound();
        if (!IsOpen(order)) return Conflict();
        if (!await CopyValues(dto, order, order)) return BadRequest();

        // Rejected PO badalne par phir se Draft ban jata hai
        order.Status = PurchaseOrderStatus.Draft;
        order.Approvals.Clear();
        await db.SaveChangesAsync();

        return Ok(new { order.Id, Code = PurchaseOrder.DisplayCode(order.Code, order.Number) });
    }

    // DELETE api/purchase-orders/5 : sirf Draft ya Rejected
    [Authorize(Policy = Policies.PurchaseOrders)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await ManagedOrders.Where(p => p.Id == id).FirstOrDefaultAsync();
        if (order is null) return NotFound();
        if (!IsOpen(order)) return Conflict();

        db.PurchaseOrders.Remove(order);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // POST api/purchase-orders/5/submit : approval chain ke pehle approver ke paas bhejta hai
    [Authorize(Policy = Policies.PurchaseOrders)]
    [HttpPost("{id:int}/submit")]
    public async Task<IActionResult> Submit(int id)
    {
        var order = await ManagedOrders.Include(p => p.Approvals).Where(p => p.Id == id).FirstOrDefaultAsync();
        if (order is null) return NotFound();
        if (!IsOpen(order)) return Conflict();

        var approverIds = await db.ApprovalSteps.OrderBy(s => s.Step).Select(s => s.UserId).ToListAsync();
        if (approverIds.Count == 0) return Problem409("noApprovers");

        // Band user ke paas PO atak jayega, isliye pehle hi rok dete hain
        if (await db.Users.AnyAsync(u => approverIds.Contains(u.Id) && !u.IsActive)) return Problem409("inactiveApprover");

        order.Approvals.Clear();
        order.Approvals.AddRange(approverIds.Select((userId, index) => new PurchaseOrderApproval
        {
            Step = index + 1,
            ApproverId = userId
        }));
        order.Status = PurchaseOrderStatus.Submitted;
        order.CurrentApproverId = approverIds[0];
        await db.SaveChangesAsync();

        return NoContent();
    }

    // POST api/purchase-orders/5/withdraw : approval se wapas lekar phir Draft
    [Authorize(Policy = Policies.PurchaseOrders)]
    [HttpPost("{id:int}/withdraw")]
    public async Task<IActionResult> Withdraw(int id)
    {
        var order = await ManagedOrders.Include(p => p.Approvals).Where(p => p.Id == id).FirstOrDefaultAsync();
        if (order is null) return NotFound();
        if (order.Status != PurchaseOrderStatus.Submitted) return Conflict();

        order.Status = PurchaseOrderStatus.Draft;
        order.CurrentApproverId = null;
        order.Approvals.Clear();
        await db.SaveChangesAsync();

        return NoContent();
    }

    // POST api/purchase-orders/5/approve
    [HttpPost("{id:int}/approve")]
    public Task<IActionResult> Approve(int id) => Decide(id, ApprovalStatus.Approved, null);

    // POST api/purchase-orders/5/reject : wajah zaroori hai
    [HttpPost("{id:int}/reject")]
    public Task<IActionResult> Reject(int id, RejectDto dto) => Decide(id, ApprovalStatus.Rejected, dto.Reason.Trim());

    // Sirf wahi faisla kar sakta hai jiska number abhi hai. Admin bhi beech mein nahi kood sakta.
    private async Task<IActionResult> Decide(int id, ApprovalStatus decision, string? comment)
    {
        var userId = User.GetUserId();
        var order = await db.PurchaseOrders.Include(p => p.Approvals)
            .Where(p => p.Id == id && p.CurrentApproverId == userId).FirstOrDefaultAsync();
        var approval = order?.NextApproval();
        if (order is null || approval is null) return Conflict();

        approval.Status = decision;
        approval.Comment = comment;
        approval.DecidedAt = DateTime.UtcNow;

        if (decision == ApprovalStatus.Rejected)
        {
            order.Status = PurchaseOrderStatus.Rejected;
            order.CurrentApproverId = null;
        }
        else
        {
            // Agla approver ho to uske paas, warna PO poora Approved
            order.CurrentApproverId = order.NextApproval()?.ApproverId;
            if (order.CurrentApproverId is null) order.Status = PurchaseOrderStatus.Approved;
        }

        await db.SaveChangesAsync();
        return NoContent();
    }

    // Jo supplier user ko dikhte hain aur Active hain. Edit mein PO ka purana supplier bhi.
    private IQueryable<Supplier> UsableSuppliers(PurchaseOrder? current)
    {
        var userId = User.GetUserId();
        var access = User.GetSupplierAccess();
        var seesAll = access == SupplierAccess.All;
        var seesOwn = access == SupplierAccess.Own;
        var usedId = current?.SupplierId;

        return db.Suppliers.Where(s =>
            s.Id == usedId || (s.IsActive && (seesAll || (seesOwn && s.OwnerId == userId))));
    }

    private IQueryable<Item> UsableItems(PurchaseOrder? current)
    {
        var usedIds = current?.Lines.Select(l => l.ItemId).ToList() ?? [];
        return db.Items.Where(i => i.IsActive || usedIds.Contains(i.Id));
    }

    // Supplier ya koi item allowed na ho to false
    private async Task<bool> CopyValues(SavePurchaseOrderDto dto, PurchaseOrder order, PurchaseOrder? current)
    {
        if (!await UsableSuppliers(current).AnyAsync(s => s.Id == dto.SupplierId)) return false;

        var itemIds = dto.Lines.Select(l => l.ItemId).ToList();
        var items = (await UsableItems(current).Where(i => itemIds.Contains(i.Id)).ToListAsync()).ToDictionary(i => i.Id);
        if (dto.Lines.Any(l => !items.ContainsKey(l.ItemId))) return false;

        order.Date = dto.Date;
        order.SupplierId = dto.SupplierId;
        order.Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim();
        order.SetLines(dto.Lines.Select(l => PurchaseOrderLine.Create(items[l.ItemId], l.Quantity, l.Rate)).ToList());
        return true;
    }

    // Database se aaye time par UTC ka nishaan nahi hota. Iske bina browser galat ghanta dikhata.
    private static DateTime? AsUtc(DateTime? time) =>
        time is null ? null : DateTime.SpecifyKind(time.Value, DateTimeKind.Utc);

    private ObjectResult Problem409(string title) => Problem(title: title, statusCode: StatusCodes.Status409Conflict);
}
