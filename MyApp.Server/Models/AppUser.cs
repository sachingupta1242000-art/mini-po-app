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

    // Admin Settings page se tay karta hai. Sirf User role par lagta hai, Admin ko sab dikhta hai.
    public SupplierAccess SupplierAccess { get; set; }
    public bool CanUseItems { get; set; } = true;
    public PurchaseOrderAccess PurchaseOrderAccess { get; set; }

    // Bell sirf unhe milti hai jinhe Admin chune. Admin ko hamesha.
    public bool ReceivesNotifications { get; set; }

    // Settings page ke kaun se tabs mile hain. Sirf Admin de sakta hai.
    public bool CanManageApprovals { get; set; }
    public bool CanManageSeries { get; set; }
    public bool CanManageNotifications { get; set; }

    // User ki chuni hui color theme. Null = default (green).
    public string? Theme { get; set; }

    public DateTime CreatedAt { get; set; }
}
