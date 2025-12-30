using LoanManagementSystem.API.Data;
using LoanManagementSystem.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        return Ok(await _context.Users.ToListAsync());
    }

    [HttpPut("users/{id}/status")]
    public async Task<IActionResult> ChangeUserStatus(int id)
    {
        var user = await _context.Users.FindAsync(id);
        user!.IsActive = !user.IsActive;
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("loan-types")]
    public async Task<IActionResult> GetLoanTypes()
    {
        return Ok(await _context.LoanTypes.ToListAsync());
    }

    [HttpPost("loan-types")]
    public async Task<IActionResult> AddLoanType(LoanType loanType)
    {
        _context.LoanTypes.Add(loanType);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpPut("loan-types/{id}/status")]
    public async Task<IActionResult> ToggleLoanType(int id)
    {
        var lt = await _context.LoanTypes.FindAsync(id);
        lt!.IsActive = !lt.IsActive;
        await _context.SaveChangesAsync();
        return Ok();
    }
}
