namespace MyApp.Server.Models;

// Ek client company (tenant). Har company ka data doosri se alag rehta hai.
public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? GstNumber { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
