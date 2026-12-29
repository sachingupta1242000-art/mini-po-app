using System.ComponentModel.DataAnnotations;

namespace MyApp.Server.Dtos;

public record ItemDto(int Id, string Code, string Name, string Unit, decimal Rate, decimal GstPercent, bool IsActive);

public class SaveItemDto
{
    [Required, StringLength(30)]
    public string Code { get; set; } = "";

    [Required, StringLength(150)]
    public string Name { get; set; } = "";

    // Unit list mein hai ya nahi, ye ItemsController check karta hai
    [Required, StringLength(10)]
    public string Unit { get; set; } = "";

    [Range(0, 99999999.99)]
    public decimal Rate { get; set; }

    [Range(0, 100)]
    public decimal GstPercent { get; set; }

    public bool IsActive { get; set; } = true;
}
