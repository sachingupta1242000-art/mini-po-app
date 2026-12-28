using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;

namespace MyApp.Server.Controllers;

[Authorize(Roles = Roles.SuperAdmin)]
[ApiController]
[Route("api/[controller]")]
public class CompaniesController(AppDbContext db, IPasswordHasher<AppUser> hasher) : ControllerBase
{
    private Expression<Func<Company, CompanyDto>> ToDto => c => new CompanyDto(
        c.Id, c.Name, c.GstNumber, c.Phone, c.IsActive, db.Users.Count(u => u.CompanyId == c.Id),
        db.CompanyLogos.Where(l => l.CompanyId == c.Id).Select(l => "/api/companies/" + l.CompanyId + "/logo?v=" + l.Version).FirstOrDefault());

    // GET api/companies
    [HttpGet]
    public Task<List<CompanyDto>> GetAll() =>
        db.Companies.OrderBy(c => c.Name).Select(ToDto).ToListAsync();

    // GET api/companies/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CompanyDto>> GetById(int id)
    {
        var company = await db.Companies.Where(c => c.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return company is null ? NotFound() : company;
    }

    // POST api/companies : company aur uska pehla Admin ek saath
    [HttpPost]
    public async Task<IActionResult> Create(CreateCompanyDto dto)
    {
        if (dto.NewLogo is not null && !IsPng(dto.NewLogo)) return BadRequest();
        if (await NameExists(dto.Name)) return Duplicate("company");

        var username = dto.Admin.Username.Trim();
        if (await db.Users.AnyAsync(u => u.Username == username)) return Duplicate("username");

        var company = new Company { CreatedAt = DateTime.UtcNow };
        CopyValues(dto, company);

        var admin = new AppUser
        {
            Company = company,
            Username = username,
            FullName = dto.Admin.FullName.Trim(),
            Role = Roles.Admin,
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = hasher.HashPassword(admin, dto.Admin.Password);

        // Ek hi SaveChanges: company, Admin aur logo ya to sab banenge, ya koi nahi
        db.Users.Add(admin);
        if (dto.NewLogo is not null)
        {
            db.CompanyLogos.Add(new CompanyLogo { Company = company, Data = dto.NewLogo, Version = NewVersion() });
        }
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = company.Id }, null);
    }

    // PUT api/companies/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCompanyDto dto)
    {
        if (dto.NewLogo is not null && !IsPng(dto.NewLogo)) return BadRequest();

        var company = await db.Companies.FindAsync(id);
        if (company is null) return NotFound();
        if (await NameExists(dto.Name, id)) return Duplicate("company");

        CopyValues(dto, company);

        if (dto.NewLogo is not null || dto.RemoveLogo)
        {
            var logo = await db.CompanyLogos.Where(l => l.CompanyId == id).FirstOrDefaultAsync();
            if (dto.NewLogo is null)
            {
                if (logo is not null) db.CompanyLogos.Remove(logo);
            }
            else if (logo is null)
            {
                db.CompanyLogos.Add(new CompanyLogo { Company = company, Data = dto.NewLogo, Version = NewVersion() });
            }
            else
            {
                logo.Data = dto.NewLogo;
                logo.Version = NewVersion();
            }
        }

        await db.SaveChangesAsync();

        return NoContent();
    }

    private static string NewVersion() => Guid.NewGuid().ToString("N");

    // File ka naam ya type badla ja sakta hai, isliye asli shuruati bytes dekhte hain
    private static bool IsPng(byte[] data) =>
        data.AsSpan().StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);

    private Task<bool> NameExists(string name, int? exceptId = null)
    {
        var trimmed = name.Trim();
        return db.Companies.AnyAsync(c => c.Name == trimmed && c.Id != exceptId);
    }

    // title se Angular ko pata chalta hai ki company ka naam duplicate hai ya username
    private ObjectResult Duplicate(string field) =>
        Problem(title: field, statusCode: StatusCodes.Status409Conflict);

    private static void CopyValues(UpdateCompanyDto dto, Company company)
    {
        company.Name = dto.Name.Trim();
        company.GstNumber = dto.GstNumber;
        company.Phone = dto.Phone;
        company.IsActive = dto.IsActive;
    }
}
