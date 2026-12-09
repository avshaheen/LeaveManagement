using LeaveManagement.Web.Domain.Entities;
using LeaveManagement.Web.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveController : ControllerBase
{
    private readonly LeaveDbContext _db;

    public LeaveController(LeaveDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var leaves = await _db.LeaveRequests.ToListAsync();
        return Ok(leaves);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LeaveRequest leave)
    {
        _db.LeaveRequests.Add(leave);
        await _db.SaveChangesAsync();
        return Ok(leave);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] LeaveRequest leave)
    {
        var existing = await _db.LeaveRequests.FindAsync(id);
        if (existing == null) return NotFound();
        existing.LeaveType = leave.LeaveType;
        existing.StartDate = leave.StartDate;
        existing.EndDate = leave.EndDate;
        existing.Reason = leave.Reason;
        existing.Status = leave.Status;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.LeaveRequests.FindAsync(id);
        if (existing == null) return NotFound();
        _db.LeaveRequests.Remove(existing);
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingNext30Days()
    {
        var leaves = await _db.LeaveRequests
            .Where(l => l.Status == "Pending" && l.StartDate <= DateTime.Today.AddDays(30))
            .ToListAsync();
        return Ok(leaves);
    }

    [HttpPut("{id}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var leave = await _db.LeaveRequests.FindAsync(id);
        if (leave == null) return NotFound();
        leave.Status = "Approved"; // approved
        await _db.SaveChangesAsync();
        return Ok(leave);
    }

    [HttpPut("{id}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        var leave = await _db.LeaveRequests.FindAsync(id);
        if (leave == null) return NotFound();
        leave.Status = "Rejected"; // rejected
        await _db.SaveChangesAsync();
        return Ok(leave);
    }
}
