using System.ComponentModel.DataAnnotations;
using MyApp.Server.Models;

namespace MyApp.Server.Dtos;

public record UserDto(
    int Id,
    string Username,
    string FullName,
    string Role,
    bool IsActive,
    SupplierAccess SupplierAccess,
    bool CanUseItems,
    PurchaseOrderAccess PurchaseOrderAccess);

// Login kiya hua user. Super Admin ki CompanyName null hoti hai.
public record SessionDto(
    int Id,
    string Username,
    string FullName,
    string Role,
    string? CompanyName,
    string? LogoUrl,
    SupplierAccess SupplierAccess,
    bool CanUseItems,
    PurchaseOrderAccess PurchaseOrderAccess,
    bool IsApprover,
    int PendingApprovals,
    string? Theme);

// SetupNeeded = abhi koi Super Admin nahi bana hai
public record AuthStatusDto(bool SetupNeeded, SessionDto? User);

public class LoginDto
{
    [Required, StringLength(50)]
    public string Username { get; set; } = "";

    [Required, StringLength(100)]
    public string Password { get; set; } = "";
}

// Nayi theme jodni ho to Angular ki theme.ts aur styles.css mein bhi jodna
public class ThemeDto
{
    [AllowedValues("green", "blue", "purple", "copper", "graphite")]
    public string Theme { get; set; } = "";
}

public class SetupDto
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(50)]
    public string Username { get; set; } = "";

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = "";
}
