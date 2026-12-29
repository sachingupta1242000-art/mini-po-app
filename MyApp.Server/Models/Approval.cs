using System.Text.Json.Serialization;

namespace MyApp.Server.Models;

// Company ki approval chain ka ek step. Admin Settings page se banata hai.
public class ApprovalStep
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int Step { get; set; }
    public int UserId { get; set; }
}

[JsonConverter(typeof(JsonStringEnumConverter<ApprovalStatus>))]
public enum ApprovalStatus
{
    Pending,
    Approved,
    Rejected
}

// Ek PO par ek approver ka faisla. Submit karte waqt chain se copy hota hai,
// isliye baad mein chain badle to pehle se bheje PO par asar nahi padta.
public class PurchaseOrderApproval
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public int Step { get; set; }
    public int ApproverId { get; set; }
    public ApprovalStatus Status { get; set; }
    public string? Comment { get; set; }
    public DateTime? DecidedAt { get; set; }
}
