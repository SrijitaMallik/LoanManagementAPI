using LoanManagementSystem.API.Data;
using LoanManagementSystem.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LoanManagementSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EMIController : ControllerBase
{
    private readonly AppDbContext _context;

    public EMIController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("my-emis")]
    public async Task<IActionResult> MyEmis()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var emis = await (from e in _context.EMIs
                          join l in _context.LoanApplications on e.LoanId equals l.LoanId
                          where l.CustomerId == userId
                          select new
                          {
                              e.EMIId,
                              e.InstallmentNumber,
                              e.DueDate,
                              e.EMIAmount,
                              e.IsPaid,
                              e.PaidDate
                          }).ToListAsync();

        return Ok(emis);
    }


    [HttpPost("pay/{emiId}")]
    public async Task<IActionResult> PayEmi(int emiId)
    {
        var emi = await _context.EMIs.FirstOrDefaultAsync(x => x.EMIId == emiId);
        if (emi == null || emi.IsPaid) return BadRequest();

        emi.IsPaid = true;
        emi.PaidDate = DateTime.UtcNow;

        _context.Payments.Add(new Payment
        {
            EMIId = emi.EMIId,
            PaidAmount = emi.EMIAmount,
            PaymentDate = DateTime.UtcNow,
            PaymentMode = "Dummy"
        });

        var left = await _context.EMIs.CountAsync(x => x.LoanId == emi.LoanId && !x.IsPaid);
        if (left == 1)
        {
            var loan = await _context.LoanApplications.FindAsync(emi.LoanId);
            loan!.Status = "Closed";
        }

        await _context.SaveChangesAsync();
        return Ok("EMI Paid");
    }
}
