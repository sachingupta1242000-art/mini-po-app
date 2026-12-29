using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Models;

namespace MyApp.Server.Data;

// Company ke PO number yahin se bante hain
public class OrderSeries(AppDbContext db)
{
    // Agla number: Admin ne set kiya ho to wo, warna pichhle PO se ek aage
    public async Task<int> NextNumber(Company company)
    {
        if (company.OrderNextNumber is int next) return next;

        var last = await db.PurchaseOrders.OrderByDescending(p => p.Number).Select(p => p.Number).FirstOrDefaultAsync();
        return last + 1;
    }

    // PO ko uska number deta hai aur series aage badhata hai. Save karna caller ka kaam hai.
    public async Task Assign(PurchaseOrder order)
    {
        var company = (await db.Companies.Where(c => c.Id == order.CompanyId).FirstOrDefaultAsync())!;
        var number = await NextNumber(company);

        // Ye number pehle ban chuka ho to agla khaali number lo
        while (await IsUsed(Format(company, number))) number++;

        order.Number = number;
        order.Code = Format(company, number);
        company.OrderNextNumber = number + 1;
    }

    public Task<bool> IsUsed(string code)
    {
        // Purane PO mein Code nahi hai, unka number PO-0001 jaisa dikhta hai. Unse bhi takrana nahi chahiye.
        var oldNumber = code.StartsWith("PO-") &&
                        int.TryParse(code[3..], NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) &&
                        PurchaseOrder.DisplayCode(null, parsed) == code
            ? parsed
            : 0;

        return db.PurchaseOrders.AnyAsync(p => p.Code == code || (p.Code == null && p.Number == oldNumber));
    }

    private static string Format(Company company, int number) =>
        PurchaseOrder.FormatCode(company.OrderPrefix, number, company.OrderDigits, company.OrderSuffix);
}
