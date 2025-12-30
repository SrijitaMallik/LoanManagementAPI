using LoanManagementSystem.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("loan-status")]
    public async Task<IActionResult> LoanStatusReport()
    {
        var report = await _context.LoanApplications
            .GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();
        return Ok(report);
    }

    [HttpGet("active-vs-closed")]
    public async Task<IActionResult> ActiveVsClosed()
    {
        var active = await _context.LoanApplications.CountAsync(x => x.Status == "Approved");
        var closed = await _context.LoanApplications.CountAsync(x => x.Status == "Closed");
        return Ok(new { Active = active, Closed = closed });
    }

    [HttpGet("emi-overview")]
    public async Task<IActionResult> EmiOverview()
    {
        var paid = await _context.EMIs.CountAsync(x => x.IsPaid);
        var unpaid = await _context.EMIs.CountAsync(x => !x.IsPaid);
        return Ok(new { Paid = paid, Unpaid = unpaid });
    }
}
