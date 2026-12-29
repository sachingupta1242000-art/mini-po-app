using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;
using MyApp.Server.Security;

namespace MyApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, IPasswordHasher<AppUser> hasher) : ControllerBase
{
    // GET api/auth/status : kaun login hai, aur Super Admin bana hai ya nahi
    [HttpGet("status")]
    public async Task<AuthStatusDto> Status()
    {
        var userId = User.GetUserId();
        var user = await db.Users.Include(u => u.Company).Where(u => u.Id == userId).FirstOrDefaultAsync();

        return new AuthStatusDto(!await SuperAdminExists(), user is null ? null : await ToDto(user));
    }

    // POST api/auth/setup : Super Admin banata hai. Ek ban jaane ke baad band ho jata hai.
    [HttpPost("setup")]
    public async Task<ActionResult<SessionDto>> Setup(SetupDto dto)
    {
        if (await SuperAdminExists()) return Conflict();

        var username = dto.Username.Trim();
        if (await db.Users.AnyAsync(u => u.Username == username)) return Conflict();

        var user = new AppUser
        {
            Username = username,
            FullName = dto.FullName.Trim(),
            Role = Roles.SuperAdmin,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = hasher.HashPassword(user, dto.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return await SignIn(user);
    }

    // POST api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<SessionDto>> Login(LoginDto dto)
    {
        var username = dto.Username.Trim();
        var user = await db.Users.Include(u => u.Company).Where(u => u.Username == username).FirstOrDefaultAsync();

        // Username galat ho ya password, jawab ek hi: isse pata nahi chalta ki kaun sa username maujood hai
        if (user is null ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
        {
            return Unauthorized();
        }

        // Account band hai, ya poori company band hai
        var companyActive = user.Role == Roles.SuperAdmin || user.Company?.IsActive == true;
        if (!user.IsActive || !companyActive) return StatusCode(StatusCodes.Status403Forbidden);

        return await SignIn(user);
    }

    // POST api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    // PUT api/auth/theme : login user apni color theme chunta hai
    [Authorize]
    [HttpPut("theme")]
    public async Task<IActionResult> SetTheme(ThemeDto dto)
    {
        var userId = User.GetUserId();
        var user = await db.Users.Where(u => u.Id == userId).FirstOrDefaultAsync();
        if (user is null) return NotFound();

        user.Theme = dto.Theme;
        await db.SaveChangesAsync();
        return NoContent();
    }

    private Task<bool> SuperAdminExists() => db.Users.AnyAsync(u => u.Role == Roles.SuperAdmin);

    private async Task<SessionDto> SignIn(AppUser user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };
        if (user.CompanyId is int companyId)
        {
            claims.Add(new Claim(ClaimsPrincipalExtensions.CompanyIdClaim, companyId.ToString()));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(principal);

        // Isi request mein company ka filter chale, iske liye user abhi se set karna padta hai
        HttpContext.User = principal;

        return await ToDto(user);
    }

    private async Task<SessionDto> ToDto(AppUser user)
    {
        var logoUrl = await db.CompanyLogos
            .Where(l => l.CompanyId == user.CompanyId)
            .Select(l => "/api/companies/" + l.CompanyId + "/logo?v=" + l.Version)
            .FirstOrDefaultAsync();

        // Chain mein ho, ya kisi PO par approver raha ho
        var isApprover = await db.ApprovalSteps.AnyAsync(s => s.UserId == user.Id) ||
                         await db.PurchaseOrders.AnyAsync(p => p.Approvals.Any(a => a.ApproverId == user.Id));
        var pending = await db.PurchaseOrders.CountAsync(p => p.CurrentApproverId == user.Id);

        return new SessionDto(
            user.Id, user.Username, user.FullName, user.Role, user.Company?.Name, logoUrl,
            LoginCheck.SuppliersFor(user.Role, user.SupplierAccess),
            LoginCheck.IsAllowed(user.Role, user.CanUseItems),
            LoginCheck.PurchaseOrdersFor(user.Role, user.PurchaseOrderAccess),
            isApprover,
            pending,
            LoginCheck.IsAllowed(user.Role, user.ReceivesNotifications),
            LoginCheck.IsAllowed(user.Role, user.CanManageApprovals),
            LoginCheck.IsAllowed(user.Role, user.CanManageSeries),
            LoginCheck.IsAllowed(user.Role, user.CanManageNotifications),
            user.Theme);
    }
}
