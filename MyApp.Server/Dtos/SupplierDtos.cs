using System.ComponentModel.DataAnnotations;

namespace MyApp.Server.Dtos;

// API se Angular ko jaane wala data
public record SupplierDto(
    int Id,
    string Name,
    string? ContactPerson,
    string Phone,
    string? Email,
    string? GstNumber,
    string? City,
    bool IsActive,
    string? OwnerName,
    bool CanEdit);

// Angular se API ko aane wala data (Add aur Edit dono ke liye)
public class SaveSupplierDto
{
    [Required, StringLength(150)]
    public string Name { get; set; } = "";

    [StringLength(100)]
    public string? ContactPerson { get; set; }

    [Required, RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Phone must be a valid 10-digit mobile number.")]
    public string Phone { get; set; } = "";

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }

    [RegularExpression(@"^\d{2}[A-Z]{5}\d{4}[A-Z][1-9A-Z]Z[0-9A-Z]$", ErrorMessage = "GST number is not valid.")]
    public string? GstNumber { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    public bool IsActive { get; set; } = true;
}
