using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Models;

namespace MyApp.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/companies/{companyId:int}/logo")]
public class CompanyLogoController(AppDbContext db) : ControllerBase
{
    // Super Admin har company ka logo dekh sakta hai, baaki sab sirf apni company ka
    [HttpGet]
    public async Task<IActionResult> Get(int companyId)
    {
        if (!User.IsInRole(Roles.SuperAdmin) && User.GetCompanyId() != companyId) return NotFound();

        var logo = await db.CompanyLogos.AsNoTracking().Where(l => l.CompanyId == companyId).FirstOrDefaultAsync();
        if (logo is null) return NotFound();

        Response.Headers.CacheControl = "private, max-age=86400";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(logo.Data, "image/png");
    }
}
