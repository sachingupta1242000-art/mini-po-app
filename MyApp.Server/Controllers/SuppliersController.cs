using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;

namespace MyApp.Server.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.User)]
[ApiController]
[Route("api/[controller]")]
public class SuppliersController(AppDbContext db) : ControllerBase
{
    // Admin: apni company ke saare suppliers. User: sirf apne.
    // Company ka filter AppDbContext khud lagata hai.
    private IQueryable<Supplier> MySuppliers
    {
        get
        {
            if (User.IsInRole(Roles.Admin)) return db.Suppliers;

            var userId = User.GetUserId();
            return db.Suppliers.Where(s => s.OwnerId == userId);
        }
    }

    // Table ki row ko DTO mein badalta hai
    private Expression<Func<Supplier, SupplierDto>> ToDto => s => new SupplierDto(
        s.Id, s.Name, s.ContactPerson, s.Phone, s.Email, s.GstNumber, s.City, s.IsActive,
        db.Users.Where(u => u.Id == s.OwnerId).Select(u => u.FullName).FirstOrDefault());

    // GET api/suppliers?search=abc
    [HttpGet]
    public async Task<List<SupplierDto>> GetAll(string? search)
    {
        var query = MySuppliers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            query = query.Where(s =>
                s.Name.Contains(text) ||
                s.Phone.Contains(text) ||
                (s.City != null && s.City.Contains(text)));
        }

        return await query.OrderBy(s => s.Name).Select(ToDto).ToListAsync();
    }

    // GET api/suppliers/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplierDto>> GetById(int id)
    {
        var supplier = await MySuppliers.Where(s => s.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return supplier is null ? NotFound() : supplier;
    }

    // POST api/suppliers
    [HttpPost]
    public async Task<IActionResult> Create(SaveSupplierDto dto)
    {
        var userId = User.GetUserId();
        if (await NameExists(dto.Name, userId)) return DuplicateName();

        var supplier = new Supplier
        {
            CompanyId = User.GetCompanyId(), // Hamesha login se, Angular se aaya hua nahi
            OwnerId = userId,
            CreatedAt = DateTime.UtcNow
        };
        CopyValues(dto, supplier);

        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, null);
    }

    // PUT api/suppliers/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveSupplierDto dto)
    {
        var supplier = await MySuppliers.Where(s => s.Id == id).FirstOrDefaultAsync();
        if (supplier is null) return NotFound();
        if (await NameExists(dto.Name, supplier.OwnerId, id)) return DuplicateName();

        CopyValues(dto, supplier);
        await db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/suppliers/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var supplier = await MySuppliers.Where(s => s.Id == id).FirstOrDefaultAsync();
        if (supplier is null) return NotFound();

        db.Suppliers.Remove(supplier);
        await db.SaveChangesAsync();

        return NoContent();
    }

    private Task<bool> NameExists(string name, int? ownerId, int? exceptId = null)
    {
        var trimmed = name.Trim();
        return db.Suppliers.AnyAsync(s => s.OwnerId == ownerId && s.Name == trimmed && s.Id != exceptId);
    }

    private ObjectResult DuplicateName() =>
        Problem(title: "A supplier with this name already exists.", statusCode: StatusCodes.Status409Conflict);

    private static void CopyValues(SaveSupplierDto dto, Supplier supplier)
    {
        supplier.Name = dto.Name.Trim();
        supplier.ContactPerson = dto.ContactPerson?.Trim();
        supplier.Phone = dto.Phone;
        supplier.Email = dto.Email?.Trim();
        supplier.GstNumber = dto.GstNumber;
        supplier.City = dto.City?.Trim();
        supplier.IsActive = dto.IsActive;
    }
}
