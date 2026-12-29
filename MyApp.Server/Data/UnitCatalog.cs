using Microsoft.EntityFrameworkCore;

namespace MyApp.Server.Data;

// Units = sabke liye common units + login user ki company ki apni units
public class UnitCatalog(AppDbContext db)
{
    private static readonly string[] CommonUnits = ["Nos", "Kg", "Mtr", "Ltr", "Box", "Set"];

    public async Task<List<string>> GetAll()
    {
        var companyUnits = await db.Units.OrderBy(u => u.Name).Select(u => u.Name).ToListAsync();
        return [.. CommonUnits, .. companyUnits];
    }

    // "kg" likha ho to bhi "Kg" milta hai. Unit na ho to null.
    public async Task<string?> Find(string name)
    {
        var units = await GetAll();
        return units.Find(u => u.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
