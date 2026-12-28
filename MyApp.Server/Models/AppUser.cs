namespace MyApp.Server.Models;

// Login karne wala user. Password kabhi seedha save nahi hota, sirf uska hash.
public class AppUser
{
    public int Id { get; set; }

    // Super Admin kisi company ka nahi hota, isliye uske liye null
    public int? CompanyId { get; set; }
    public Company? Company { get; set; }

    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = Roles.User;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
