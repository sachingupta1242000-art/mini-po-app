namespace MyApp.Server.Models;

// Logo alag table mein hai, taaki company padhte waqt har baar image load na ho
public class CompanyLogo
{
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public byte[] Data { get; set; } = [];

    // Har naye logo par badalta hai, taaki browser purana logo na dikhaye
    public string Version { get; set; } = "";
}
