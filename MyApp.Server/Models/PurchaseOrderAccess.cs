using System.Text.Json.Serialization;

namespace MyApp.Server.Models;

// Admin har user ke liye tay karta hai. Approver ko apne paas aaye PO hamesha dikhte hain, None ho tab bhi.
[JsonConverter(typeof(JsonStringEnumConverter<PurchaseOrderAccess>))]
public enum PurchaseOrderAccess
{
    Own,  // PO bana sakta hai, sirf apne dikhte hain
    All,  // PO bana sakta hai, company ke saare dikhte hain
    None  // PO nahi bana sakta
}
