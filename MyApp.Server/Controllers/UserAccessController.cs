using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;

namespace MyApp.Server.Controllers;

// Settings page: kis user ko kya dikhega, aur Settings ke kaun se tabs milenge. Sirf Admin ke liye.
[Authorize(Roles = Roles.Admin)]
[ApiController]
[Route("api/user-access")]
public class UserAccessController(AppDbContext db) : ControllerBase
{
    private IQueryable<AppUser> CompanyUsers
    {
        get
        {
            var companyId = User.GetCompanyId();
            return db.Users.Where(u => u.CompanyId == companyId);
        }
    }

    // GET api/user-access
    [HttpGet]
    public Task<List<UserAccessRowDto>> GetAll() =>
        CompanyUsers
            .OrderBy(u => u.FullName)
            .Select(u => new UserAccessRowDto(
                u.Id, u.FullName, u.Role, u.SupplierAccess, u.CanUseItems, u.PurchaseOrderAccess,
                u.ReceivesNotifications, u.CanManageApprovals, u.CanManageSeries, u.CanManageNotifications))
            .ToListAsync();

    // PUT api/user-access/5 : menu aur data ka access
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UserAccessDto dto)
    {
        var user = await FindUser(id);
        if (user is null) return NotFound();

        user.SupplierAccess = dto.SupplierAccess;
        user.CanUseItems = dto.CanUseItems;
        user.PurchaseOrderAccess = dto.PurchaseOrderAccess;
        user.ReceivesNotifications = dto.ReceivesNotifications;
        await db.SaveChangesAsync();

        return NoContent();
    }

    // PUT api/user-access/5/settings : Settings ke tabs
    [HttpPut("{id:int}/settings")]
    public async Task<IActionResult> UpdateSettings(int id, SettingsAccessDto dto)
    {
        var user = await FindUser(id);
        if (user is null) return NotFound();

        user.CanManageApprovals = dto.CanManageApprovals;
        user.CanManageSeries = dto.CanManageSeries;
        user.CanManageNotifications = dto.CanManageNotifications;
        await db.SaveChangesAsync();

        return NoContent();
    }

    // Admin ka access kam nahi hota, isliye sirf User role
    private Task<AppUser?> FindUser(int id) =>
        CompanyUsers.Where(u => u.Id == id && u.Role == Roles.User).FirstOrDefaultAsync();
}
