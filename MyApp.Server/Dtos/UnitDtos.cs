using System.ComponentModel.DataAnnotations;

namespace MyApp.Server.Dtos;

public class UnitDto
{
    [Required, StringLength(10)]
    public string Name { get; set; } = "";
}
