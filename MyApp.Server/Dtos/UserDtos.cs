using System.ComponentModel.DataAnnotations;
using MyApp.Server.Models;

namespace MyApp.Server.Dtos;

// Admin naya user banata hai: naam, username, password SetupDto se aate hain
public class CreateUserDto : SetupDto
{
    [Required, RegularExpression("^(Admin|User)$")]
    public string Role { get; set; } = "User";
}

public class UpdateUserDto
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, RegularExpression("^(Admin|User)$")]
    public string Role { get; set; } = "User";

    public bool IsActive { get; set; } = true;

    // Khaali ho to purana password hi rahega
    [StringLength(100, MinimumLength = 8)]
    public string? NewPassword { get; set; }
}

// Settings page se: user ko kya dikhega
public class UserAccessDto
{
    [EnumDataType(typeof(SupplierAccess))]
    public SupplierAccess SupplierAccess { get; set; }

    public bool CanUseItems { get; set; }

    [EnumDataType(typeof(PurchaseOrderAccess))]
    public PurchaseOrderAccess PurchaseOrderAccess { get; set; }

    public bool ReceivesNotifications { get; set; }
}

// Settings page ki table ki ek row
public record UserAccessRowDto(
    int Id,
    string FullName,
    string Role,
    SupplierAccess SupplierAccess,
    bool CanUseItems,
    PurchaseOrderAccess PurchaseOrderAccess,
    bool ReceivesNotifications,
    bool CanManageApprovals,
    bool CanManageSeries,
    bool CanManageNotifications);

// User ko Settings page ke kaun se tabs milenge
public class SettingsAccessDto
{
    public bool CanManageApprovals { get; set; }
    public bool CanManageSeries { get; set; }
    public bool CanManageNotifications { get; set; }
}
