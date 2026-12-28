namespace MyApp.Server.Models;

// Database ki Suppliers table ki ek row
public class Supplier
{
    public int Id { get; set; }

    // Kis company ka data hai
    public int? CompanyId { get; set; }

    // Kis user ne banaya
    public int? OwnerId { get; set; }

    public string Name { get; set; } = "";
    public string? ContactPerson { get; set; }
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public string? GstNumber { get; set; }
    public string? City { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
