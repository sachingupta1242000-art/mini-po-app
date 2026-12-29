using System.Text.Json.Serialization;

namespace MyApp.Server.Models;

// Admin har user ke liye tay karta hai. Own pehla (0) hai, isliye wahi default hai.
[JsonConverter(typeof(JsonStringEnumConverter<SupplierAccess>))]
public enum SupplierAccess
{
    Own,  // sirf apne suppliers
    All,  // company ke saare dekh sakta hai, badal sirf apne sakta hai
    None  // Suppliers page hi band
}
