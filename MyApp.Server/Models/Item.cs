namespace MyApp.Server.Models;

// Item master. Poori company ke liye common hai, supplier ki tarah user ke hisaab se alag nahi.
public class Item
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";

    // Paise ke liye hamesha decimal, double nahi (double mein rounding ki galti aati hai)
    public decimal Rate { get; set; }
    public decimal GstPercent { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
