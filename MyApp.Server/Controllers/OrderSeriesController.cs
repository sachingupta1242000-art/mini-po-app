using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;
using MyApp.Server.Security;

namespace MyApp.Server.Controllers;

// Settings page: PO number ka prefix, suffix, ank aur agla number
[Authorize(Policy = Policies.ManageSeries)]
[ApiController]
[Route("api/order-series")]
public class OrderSeriesController(AppDbContext db, OrderSeries series) : ControllerBase
{
    [HttpGet]
    public async Task<OrderSeriesDto> Get()
    {
        var company = await MyCompany();
        return new OrderSeriesDto
        {
            Prefix = company.OrderPrefix,
            Suffix = company.OrderSuffix,
            Digits = company.OrderDigits,
            NextNumber = await series.NextNumber(company)
        };
    }

    [HttpPut]
    public async Task<IActionResult> Save(OrderSeriesDto dto)
    {
        var prefix = dto.Prefix?.Trim() ?? "";
        var suffix = dto.Suffix?.Trim() ?? "";

        // Agla number pehle se kisi PO ka ho to Admin ko abhi bata do
        if (await series.IsUsed(PurchaseOrder.FormatCode(prefix, dto.NextNumber, dto.Digits, suffix))) return Conflict();

        var company = await MyCompany();
        company.OrderPrefix = prefix;
        company.OrderSuffix = suffix;
        company.OrderDigits = dto.Digits;
        company.OrderNextNumber = dto.NextNumber;
        await db.SaveChangesAsync();

        return NoContent();
    }

    private async Task<Company> MyCompany()
    {
        var companyId = User.GetCompanyId();
        return (await db.Companies.Where(c => c.Id == companyId).FirstOrDefaultAsync())!;
    }
}
