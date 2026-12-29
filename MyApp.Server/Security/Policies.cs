namespace MyApp.Server.Security;

// Controller par [Authorize(Policy = Policies.Items)] likhne se menu access API par bhi lagta hai
public static class Policies
{
    public const string Suppliers = "Suppliers";
    public const string Items = "Items";
}
