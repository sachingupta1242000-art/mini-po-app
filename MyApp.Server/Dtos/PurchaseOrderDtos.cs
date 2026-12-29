using System.ComponentModel.DataAnnotations;
using MyApp.Server.Models;

namespace MyApp.Server.Dtos;

// List page ki ek row
public record PurchaseOrderRowDto(
    int Id,
    string Code,
    DateOnly Date,
    string? SupplierName,
    string? OwnerName,
    decimal Total,
    PurchaseOrderStatus Status,
    string? WaitingFor,
    bool CanEdit,
    bool CanWithdraw);

public record PurchaseOrderLineDto(
    int ItemId, string ItemCode, string ItemName, string Unit,
    decimal Quantity, decimal Rate, decimal GstPercent, decimal Amount, decimal GstAmount);

public record PurchaseOrderApprovalDto(
    int Step, string ApproverName, ApprovalStatus Status, string? Comment, DateTime? DecidedAt);

public record PurchaseOrderSupplierDto(int Id, string Name, string Phone, string? GstNumber, string? City);

// Can... = login user abhi kya kar sakta hai. Angular isi se buttons dikhata hai.
public record PurchaseOrderDto(
    int Id,
    string Code,
    DateOnly Date,
    PurchaseOrderSupplierDto Supplier,
    string OwnerName,
    string? Notes,
    PurchaseOrderStatus Status,
    decimal SubTotal,
    decimal GstTotal,
    decimal Total,
    List<PurchaseOrderLineDto> Lines,
    List<PurchaseOrderApprovalDto> Approvals,
    bool CanEdit,
    bool CanWithdraw,
    bool CanDecide);

public record SupplierOptionDto(int Id, string Name);
public record ItemOptionDto(int Id, string Code, string Name, string Unit, decimal Rate, decimal GstPercent);

// PO form ke dropdowns
public record PurchaseOrderOptionsDto(List<SupplierOptionDto> Suppliers, List<ItemOptionDto> Items);

public class SavePurchaseOrderDto
{
    public DateOnly Date { get; set; }

    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [Required, MinLength(1), MaxLength(50)]
    public List<SavePurchaseOrderLineDto> Lines { get; set; } = [];
}

public class SavePurchaseOrderLineDto
{
    [Range(1, int.MaxValue)]
    public int ItemId { get; set; }

    [Range(0.001, 999999.999)]
    public decimal Quantity { get; set; }

    [Range(0, 99999999.99)]
    public decimal Rate { get; set; }
}

public class RejectDto
{
    [Required, StringLength(200)]
    public string Reason { get; set; } = "";
}

// Settings page: PO number ka format
public class OrderSeriesDto
{
    [StringLength(15), RegularExpression("^[A-Za-z0-9/_. -]*$")]
    public string? Prefix { get; set; }

    [StringLength(15), RegularExpression("^[A-Za-z0-9/_. -]*$")]
    public string? Suffix { get; set; }

    [Range(1, 8)]
    public int Digits { get; set; }

    [Range(1, 99999999)]
    public int NextNumber { get; set; }
}

public record ApproverDto(int UserId, string FullName, bool IsActive);

public class SaveApprovalChainDto
{
    // Isi order mein approval hoga
    [Required, MaxLength(10)]
    public List<int> UserIds { get; set; } = [];
}
