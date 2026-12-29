namespace MyApp.Server.Models;

// Ek client company (tenant). Har company ka data doosri se alag rehta hai.
public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? GstNumber { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;

    // PO number ka format: prefix + number + suffix, jaise PO/0001/26-27
    public string OrderPrefix { get; set; } = "PO-";
    public string OrderSuffix { get; set; } = "";
    public int OrderDigits { get; set; } = 4;

    // Agle PO ka number. Null = pichhle PO se ek aage.
    public int? OrderNextNumber { get; set; }

    public DateTime CreatedAt { get; set; }
}
