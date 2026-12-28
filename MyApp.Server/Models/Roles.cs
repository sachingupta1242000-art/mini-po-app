namespace MyApp.Server.Models;

public static class Roles
{
    // App ka malik: companies banata hai. Kisi company ka data nahi dekhta.
    public const string SuperAdmin = "SuperAdmin";

    // Client company ka admin: apni company ke users aur saara data
    public const string Admin = "Admin";

    // Client company ka user: sirf apna data
    public const string User = "User";
}
