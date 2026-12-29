using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;
using MyApp.Server.Security;

namespace MyApp.Server.Controllers;

// Company ka filter AppDbContext khud lagata hai, isliye yahan db.Items = sirf apni company ke items
[Authorize(Policy = Policies.Items)]
[ApiController]
[Route("api/[controller]")]
public class ItemsController(AppDbContext db, UnitCatalog units) : ControllerBase
{
    private static readonly Expression<Func<Item, ItemDto>> ToDto = i => new ItemDto(
        i.Id, i.Code, i.Name, i.Unit, i.Rate, i.GstPercent, i.IsActive);

    // GET api/items?search=abc
    [HttpGet]
    public async Task<List<ItemDto>> GetAll(string? search)
    {
        var query = db.Items.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            query = query.Where(i => i.Code.Contains(text) || i.Name.Contains(text));
        }

        return await query.OrderBy(i => i.Name).Select(ToDto).ToListAsync();
    }

    // GET api/items/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItemDto>> GetById(int id)
    {
        var item = await db.Items.Where(i => i.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return item is null ? NotFound() : item;
    }

    // POST api/items
    [HttpPost]
    public async Task<IActionResult> Create(SaveItemDto dto)
    {
        var unit = await units.Find(dto.Unit);
        if (unit is null) return UnknownUnit();
        if (await CodeExists(dto.Code)) return DuplicateCode();

        var item = new Item
        {
            CompanyId = User.GetCompanyId()!.Value, // Hamesha login se, Angular se aaya hua nahi
            CreatedAt = DateTime.UtcNow
        };
        CopyValues(dto, unit, item);

        db.Items.Add(item);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, null);
    }

    // PUT api/items/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveItemDto dto)
    {
        var item = await db.Items.Where(i => i.Id == id).FirstOrDefaultAsync();
        if (item is null) return NotFound();

        var unit = await units.Find(dto.Unit);
        if (unit is null) return UnknownUnit();
        if (await CodeExists(dto.Code, id)) return DuplicateCode();

        CopyValues(dto, unit, item);
        await db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/items/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Items.Where(i => i.Id == id).FirstOrDefaultAsync();
        if (item is null) return NotFound();

        // PO mein use ho chuka item delete nahi hota, use Inactive kar sakte hain
        if (await db.PurchaseOrders.AnyAsync(p => p.Lines.Any(l => l.ItemId == id))) return Conflict();

        db.Items.Remove(item);
        await db.SaveChangesAsync();

        return NoContent();
    }

    private Task<bool> CodeExists(string code, int? exceptId = null)
    {
        var cleaned = CleanCode(code);
        return db.Items.AnyAsync(i => i.Code == cleaned && i.Id != exceptId);
    }

    private ObjectResult UnknownUnit() =>
        Problem(title: "This unit does not exist.", statusCode: StatusCodes.Status400BadRequest);

    private ObjectResult DuplicateCode() =>
        Problem(title: "An item with this code already exists.", statusCode: StatusCodes.Status409Conflict);

    // " it-01 " aur "IT-01" ek hi code hain
    private static string CleanCode(string code) => code.Trim().ToUpperInvariant();

    private static void CopyValues(SaveItemDto dto, string unit, Item item)
    {
        item.Code = CleanCode(dto.Code);
        item.Name = dto.Name.Trim();
        item.Unit = unit;
        item.Rate = dto.Rate;
        item.GstPercent = dto.GstPercent;
        item.IsActive = dto.IsActive;
    }
}
