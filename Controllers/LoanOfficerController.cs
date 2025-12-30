using LoanManagementSystem.API.Data;
using LoanManagementSystem.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LoanManagementSystem.API.Controllers;

[Authorize(Roles = "LoanOfficer")]
[ApiController]
[Route("api/[controller]")]
public class LoanOfficerController : ControllerBase
{
    private readonly AppDbContext _context;

    public LoanOfficerController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("applications")]
    public async Task<IActionResult> GetApplications()
    {
        return Ok(await _context.LoanApplications.Where(x => x.Status == "Applied").ToListAsync());
    }

    [HttpPut("{id}/decision")]
    public async Task<IActionResult> DecideLoan(int id, [FromQuery] bool approve)
    {
        var loan = await _context.LoanApplications.FindAsync(id);
        if (loan == null) return NotFound();

        if (!approve)
        {
            loan.Status = "Rejected";
            await _context.SaveChangesAsync();
            return Ok("Rejected");
        }

        loan.Status = "Approved";
        loan.ApprovedDate = DateTime.UtcNow;
        loan.ApprovedBy = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var loanType = await _context.LoanTypes.FindAsync(loan.LoanTypeId);

        var P = loan.LoanAmount;
        var r = loanType!.InterestRate / 100 / 12;
        var n = loan.TenureMonths;
        var emi = P * r * (decimal)Math.Pow((double)(1 + r), n) /
                  ((decimal)Math.Pow((double)(1 + r), n) - 1);

        for (int i = 1; i <= n; i++)
        {
            _context.EMIs.Add(new EMI
            {
                LoanId = loan.LoanId,
                InstallmentNumber = i,
                DueDate = DateTime.UtcNow.AddMonths(i),
                EMIAmount = Math.Round(emi, 2)
            });
        }

        await _context.SaveChangesAsync();
        return Ok("Approved & EMI Generated");
    }
}
