namespace MyApp.Server.Security;

// Controller par [Authorize(Policy = Policies.Items)] likhne se menu access API par bhi lagta hai
public static class Policies
{
    public const string Suppliers = "Suppliers";
    public const string Items = "Items";

    // PO banane aur bhejne ke liye. Approve karne ke liye iski zaroorat nahi.
    public const string PurchaseOrders = "PurchaseOrders";

    // Settings page ke tabs
    public const string ManageApprovals = "ManageApprovals";
    public const string ManageSeries = "ManageSeries";
    public const string ManageNotifications = "ManageNotifications";
}
