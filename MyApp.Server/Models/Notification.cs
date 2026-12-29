using System.Text.Json.Serialization;

namespace MyApp.Server.Models;

[JsonConverter(typeof(JsonStringEnumConverter<NotificationEvent>))]
public enum NotificationEvent
{
    Created,    // naya PO bana
    Submitted,  // aapke approval ka wait hai
    Approved,   // ek approver ne haan kar di
    Rejected    // approver ne mana kar diya
}

// Bell ki ek notification. Ek ghatna par har recipient ki apni row banti hai.
public class Notification
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int RecipientId { get; set; }

    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public NotificationEvent Event { get; set; }
    public int ActorId { get; set; }

    // Company ke template se bana message. Template na ho to null: tab Angular
    // default message user ki apni bhasha mein dikhata hai.
    public string? Message { get; set; }

    // Reject ki wajah
    public string? Reason { get; set; }

    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Company ka apna message. Jis event ki row nahi, uska default chalta hai.
public class NotificationTemplate
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public NotificationEvent Event { get; set; }
    public string Text { get; set; } = "";
}
