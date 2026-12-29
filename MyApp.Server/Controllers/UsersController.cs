using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;

namespace MyApp.Server.Controllers;

[Authorize(Roles = Roles.Admin)] // Baaki sabko 403 milega
[ApiController]
[Route("api/[controller]")]
public class UsersController(AppDbContext db, IPasswordHasher<AppUser> hasher) : ControllerBase
{
    // Sirf Admin ki apni company ke users. Har query yahin se shuru hoti hai.
    private IQueryable<AppUser> CompanyUsers
    {
        get
        {
            var companyId = User.GetCompanyId();
            return db.Users.Where(u => u.CompanyId == companyId);
        }
    }

    private static readonly Expression<Func<AppUser, UserDto>> ToDto = u =>
        new UserDto(u.Id, u.Username, u.FullName, u.Role, u.IsActive, u.SupplierAccess, u.CanUseItems,
            u.PurchaseOrderAccess);

    // GET api/users
    [HttpGet]
    public Task<List<UserDto>> GetAll() =>
        CompanyUsers.OrderBy(u => u.FullName).Select(ToDto).ToListAsync();

    // GET api/users/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await CompanyUsers.Where(u => u.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return user is null ? NotFound() : user;
    }

    // POST api/users
    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        var username = dto.Username.Trim();
        // Username poori app mein unique hai, kyunki login page company nahi poochta
        if (await db.Users.AnyAsync(u => u.Username == username)) return Conflict();

        var user = new AppUser
        {
            CompanyId = User.GetCompanyId(),
            Username = username,
            FullName = dto.FullName.Trim(),
            Role = dto.Role,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = hasher.HashPassword(user, dto.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ToDto.Compile()(user));
    }

    // PUT api/users/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserDto dto)
    {
        var user = await CompanyUsers.Where(u => u.Id == id).FirstOrDefaultAsync();
        if (user is null) return NotFound();

        // Admin khud ko band ya normal user nahi kar sakta, warna company mein koi Admin nahi bachega
        if (id == User.GetUserId() && (!dto.IsActive || dto.Role != Roles.Admin)) return BadRequest();

        user.FullName = dto.FullName.Trim();
        user.Role = dto.Role;
        user.IsActive = dto.IsActive;
        if (!string.IsNullOrEmpty(dto.NewPassword))
        {
            user.PasswordHash = hasher.HashPassword(user, dto.NewPassword);
        }

        await db.SaveChangesAsync();
        return NoContent();
    }

    // PUT api/users/5/access : Settings page se menu aur data ka access
    [HttpPut("{id:int}/access")]
    public async Task<IActionResult> UpdateAccess(int id, UserAccessDto dto)
    {
        // Admin ka access kam nahi hota, isliye sirf User role
        var user = await CompanyUsers.Where(u => u.Id == id && u.Role == Roles.User).FirstOrDefaultAsync();
        if (user is null) return NotFound();

        user.SupplierAccess = dto.SupplierAccess;
        user.CanUseItems = dto.CanUseItems;
        user.PurchaseOrderAccess = dto.PurchaseOrderAccess;
        await db.SaveChangesAsync();

        return NoContent();
    }
}
