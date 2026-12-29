using System.Text.RegularExpressions;

namespace MyApp.Server.Models;

// Template mein {poNumber} jaise shabd. Naya jodna ho to Angular ki notification.ts mein bhi jodna.
public static partial class MessageTemplate
{
    private static readonly string[] Names = ["poNumber", "user", "createdBy", "supplier", "total", "date"];

    // {reason} sirf Rejected mein hota hai
    public static bool IsValid(NotificationEvent type, string text) =>
        Placeholder().Matches(text).Select(m => m.Groups[1].Value).All(name =>
            Names.Contains(name) || (name == "reason" && type == NotificationEvent.Rejected));

    // Ek hi baar mein sab badalta hai, isliye supplier ke naam mein "{total}" likha ho to wo nahi badlega
    public static string Fill(string text, IReadOnlyDictionary<string, string> values) =>
        Placeholder().Replace(text, m => values.GetValueOrDefault(m.Groups[1].Value, m.Value));

    [GeneratedRegex(@"\{([^{}]*)\}")]
    private static partial Regex Placeholder();
}
