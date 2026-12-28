using System.ComponentModel.DataAnnotations;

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
