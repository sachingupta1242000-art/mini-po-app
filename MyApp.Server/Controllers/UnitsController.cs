using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;
using MyApp.Server.Security;

namespace MyApp.Server.Controllers;

[Authorize(Policy = Policies.Items)]
[ApiController]
[Route("api/[controller]")]
public class UnitsController(AppDbContext db, UnitCatalog units) : ControllerBase
{
    // GET api/units
    [HttpGet]
    public Task<List<string>> GetAll() => units.GetAll();

    // POST api/units : unit pehle se ho to wahi wapas milti hai, dobara nahi banti
    [HttpPost]
    public async Task<UnitDto> Create(UnitDto dto)
    {
        var existing = await units.Find(dto.Name);
        if (existing is not null) return new UnitDto { Name = existing };

        var unit = new Unit { CompanyId = User.GetCompanyId()!.Value, Name = dto.Name.Trim() };
        db.Units.Add(unit);
        await db.SaveChangesAsync();

        return new UnitDto { Name = unit.Name };
    }
}
