using LoanManagementSystem.API.Data;
using LoanManagementSystem.API.DTOs;
using LoanManagementSystem.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LoanManagementSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LoanController : ControllerBase
{
    private readonly AppDbContext _context;

    public LoanController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("apply")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> ApplyLoan(ApplyLoanDTO dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var loanType = await _context.LoanTypes.FirstOrDefaultAsync(x => x.LoanTypeId == dto.LoanTypeId && x.IsActive);
        if (loanType == null) return BadRequest("Invalid loan type");

        if (dto.LoanAmount < loanType.MinAmount || dto.LoanAmount > loanType.MaxAmount)
            return BadRequest("Invalid loan amount");

        if (dto.TenureMonths > loanType.MaxTenureMonths)
            return BadRequest("Invalid tenure");

        var loan = new LoanApplication
        {
            CustomerId = userId,
            LoanTypeId = dto.LoanTypeId,
            LoanAmount = dto.LoanAmount,
            TenureMonths = dto.TenureMonths,
            Status = "Applied",
            AppliedDate = DateTime.UtcNow
        };

        _context.LoanApplications.Add(loan);
        await _context.SaveChangesAsync();

        return Ok("Loan Applied Successfully");
    }

    [HttpGet("my-loans")]
    public async Task<IActionResult> MyLoans()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _context.LoanApplications.Where(x => x.CustomerId == userId).ToListAsync());
    }
}
