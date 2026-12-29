using System.ComponentModel.DataAnnotations;
using MyApp.Server.Models;

namespace MyApp.Server.Dtos;

public record NotificationListDto(int Unread, List<NotificationDto> Items);

// Message null ho to Angular default message banata hai
public record NotificationDto(
    int Id,
    NotificationEvent Event,
    string? Message,
    string? Reason,
    string ActorName,
    DateTime CreatedAt,
    bool IsRead,
    NotificationOrderDto Order);

public record NotificationOrderDto(
    int Id,
    string Code,
    DateOnly Date,
    string SupplierName,
    decimal Total,
    int ItemCount,
    PurchaseOrderStatus Status,
    string CreatedBy,
    DateTime CreatedAt,
    List<NotificationDecisionDto> Decisions);

// Kisne approve ya reject kiya, aur kab
public record NotificationDecisionDto(string Name, ApprovalStatus Status, DateTime DecidedAt);

// Text khaali ho to us event ka default message
public class NotificationTemplateDto
{
    [EnumDataType(typeof(NotificationEvent))]
    public NotificationEvent Event { get; set; }

    [StringLength(200)]
    public string? Text { get; set; }
}
