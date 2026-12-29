namespace MyApp.Server.Models;

// Company ki apni jodi hui unit. Common units (Nos, Kg...) UnitCatalog mein hain.
public class Unit
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = "";
}
