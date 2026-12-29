using System.Text.Json.Serialization;

namespace MyApp.Server.Models;

[JsonConverter(typeof(JsonStringEnumConverter<PurchaseOrderStatus>))]
public enum PurchaseOrderStatus
{
    Draft,      // ban raha hai, badal sakte hain
    Submitted,  // approvers ke paas hai, badal nahi sakte
    Approved,   // saare approvers ne haan kar di
    Rejected    // kisi ek ne mana kar diya, badalkar dobara bhej sakte hain
}

public class PurchaseOrder
{
    public int Id { get; set; }
    public int CompanyId { get; set; }

    // Har company ka apna 1, 2, 3... Screen par PO-0001 dikhta hai.
    public int Number { get; set; }
    public DateOnly Date { get; set; }
    public int SupplierId { get; set; }
    public string? Notes { get; set; }
    public int OwnerId { get; set; }
    public DateTime CreatedAt { get; set; }

    public PurchaseOrderStatus Status { get; set; }

    // Abhi kiske approval ka wait hai. Submitted na ho to null.
    public int? CurrentApproverId { get; set; }

    public decimal SubTotal { get; set; }
    public decimal GstTotal { get; set; }
    public decimal Total { get; set; }

    public List<PurchaseOrderLine> Lines { get; set; } = [];
    public List<PurchaseOrderApproval> Approvals { get; set; } = [];

    // Total hamesha server banata hai, Angular se aaya hua nahi maante
    public void SetLines(IEnumerable<PurchaseOrderLine> lines)
    {
        Lines.Clear();
        Lines.AddRange(lines);
        SubTotal = Lines.Sum(l => l.Amount);
        GstTotal = Lines.Sum(l => l.GstAmount);
        Total = SubTotal + GstTotal;
    }

    // Pehla approver jisne abhi faisla nahi kiya
    public PurchaseOrderApproval? NextApproval() =>
        Approvals.Where(a => a.Status == ApprovalStatus.Pending).OrderBy(a => a.Step).FirstOrDefault();
}

// Item ki details yahan copy hoti hain. Baad mein item ka rate badle to purana PO nahi badalta.
public class PurchaseOrderLine
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal GstPercent { get; set; }
    public decimal Amount { get; set; }
    public decimal GstAmount { get; set; }

    public static PurchaseOrderLine Create(Item item, decimal quantity, decimal rate)
    {
        quantity = decimal.Round(quantity, 3, MidpointRounding.AwayFromZero);
        rate = decimal.Round(rate, 2, MidpointRounding.AwayFromZero);
        var amount = decimal.Round(quantity * rate, 2, MidpointRounding.AwayFromZero);

        return new PurchaseOrderLine
        {
            ItemId = item.Id,
            ItemCode = item.Code,
            ItemName = item.Name,
            Unit = item.Unit,
            Quantity = quantity,
            Rate = rate,
            GstPercent = item.GstPercent,
            Amount = amount,
            GstAmount = decimal.Round(amount * item.GstPercent / 100, 2, MidpointRounding.AwayFromZero)
        };
    }
}
