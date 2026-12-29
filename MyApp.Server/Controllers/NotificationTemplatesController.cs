using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;
using MyApp.Server.Security;

namespace MyApp.Server.Controllers;

// Settings page: bell ke messages company apne hisaab se likhti hai
[Authorize(Policy = Policies.ManageNotifications)]
[ApiController]
[Route("api/notification-templates")]
public class NotificationTemplatesController(AppDbContext db) : ControllerBase
{
    // GET api/notification-templates : sirf badle hue messages
    [HttpGet]
    public Task<List<NotificationTemplateDto>> Get() =>
        db.NotificationTemplates
            .Select(t => new NotificationTemplateDto { Event = t.Event, Text = t.Text })
            .ToListAsync();

    // PUT api/notification-templates : khaali text = default par wapas
    [HttpPut]
    public async Task<IActionResult> Save(List<NotificationTemplateDto> dtos)
    {
        var texts = dtos
            .Where(d => !string.IsNullOrWhiteSpace(d.Text))
            .GroupBy(d => d.Event)
            .ToDictionary(g => g.Key, g => g.Last().Text!.Trim());
        if (texts.Any(t => !MessageTemplate.IsValid(t.Key, t.Value))) return BadRequest();

        var saved = await db.NotificationTemplates.ToListAsync();
        foreach (var type in Enum.GetValues<NotificationEvent>())
        {
            var old = saved.FirstOrDefault(t => t.Event == type);
            if (!texts.TryGetValue(type, out var text))
            {
                if (old is not null) db.NotificationTemplates.Remove(old);
            }
            else if (old is not null)
            {
                old.Text = text;
            }
            else
            {
                db.NotificationTemplates.Add(new NotificationTemplate
                {
                    CompanyId = User.GetCompanyId()!.Value,
                    Event = type,
                    Text = text
                });
            }
        }
        await db.SaveChangesAsync();

        return NoContent();
    }
}
