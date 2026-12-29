using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Server.Data;
using MyApp.Server.Dtos;
using MyApp.Server.Models;
using MyApp.Server.Security;

namespace MyApp.Server.Controllers;

// Settings page: PO kaun-kaun, kis order mein approve karega
[Authorize(Policy = Policies.ManageApprovals)]
[ApiController]
[Route("api/approval-chain")]
public class ApprovalChainController(AppDbContext db) : ControllerBase
{
    // GET api/approval-chain
    [HttpGet]
    public async Task<List<ApproverDto>> Get()
    {
        var userIds = await db.ApprovalSteps.OrderBy(s => s.Step).Select(s => s.UserId).ToListAsync();
        var users = await db.Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new ApproverDto(u.Id, u.FullName, u.IsActive))
            .ToListAsync();

        return userIds.Select(id => users.First(u => u.UserId == id)).ToList();
    }

    // GET api/approval-chain/candidates : jinhe approver bana sakte hain
    [HttpGet("candidates")]
    public Task<List<ApproverDto>> GetCandidates()
    {
        var companyId = User.GetCompanyId();
        return db.Users
            .Where(u => u.CompanyId == companyId && u.IsActive)
            .OrderBy(u => u.FullName)
            .Select(u => new ApproverDto(u.Id, u.FullName, u.IsActive))
            .ToListAsync();
    }

    // PUT api/approval-chain : poori list ek saath badalti hai
    [HttpPut]
    public async Task<IActionResult> Save(SaveApprovalChainDto dto)
    {
        var companyId = User.GetCompanyId()!.Value;
        var known = await db.Users.Where(u => u.CompanyId == companyId).Select(u => u.Id).ToListAsync();

        // Har approver apni company ka ho, aur ek hi baar aaye
        if (dto.UserIds.Distinct().Count() != dto.UserIds.Count || dto.UserIds.Except(known).Any()) return BadRequest();

        db.ApprovalSteps.RemoveRange(await db.ApprovalSteps.ToListAsync());
        db.ApprovalSteps.AddRange(dto.UserIds.Select((userId, index) => new ApprovalStep
        {
            CompanyId = companyId,
            Step = index + 1,
            UserId = userId
        }));
        await db.SaveChangesAsync();

        return NoContent();
    }
}
