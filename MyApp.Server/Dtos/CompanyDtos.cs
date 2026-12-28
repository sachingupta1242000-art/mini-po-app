using System.ComponentModel.DataAnnotations;

namespace MyApp.Server.Dtos;

public record CompanyDto(int Id, string Name, string? GstNumber, string? Phone, bool IsActive, int UserCount, string? LogoUrl);

public class UpdateCompanyDto
{
    [Required, StringLength(150)]
    public string Name { get; set; } = "";

    [RegularExpression(@"^\d{2}[A-Z]{5}\d{4}[A-Z][1-9A-Z]Z[0-9A-Z]$", ErrorMessage = "GST number is not valid.")]
    public string? GstNumber { get; set; }

    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Phone must be a valid 10-digit mobile number.")]
    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    // Naya logo (PNG). Null ho to purana logo waise hi rahega.
    [MaxLength(1024 * 1024)]
    public byte[]? NewLogo { get; set; }

    public bool RemoveLogo { get; set; }
}

// Nayi company ke saath uska pehla Admin bhi banta hai
public class CreateCompanyDto : UpdateCompanyDto
{
    [Required]
    public SetupDto Admin { get; set; } = new();
}
