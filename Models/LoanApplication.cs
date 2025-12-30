using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.API.Models;

public class LoanApplication
{
    [Key]
    public int LoanId { get; set; }
    public int CustomerId { get; set; }
    public int LoanTypeId { get; set; }
    public decimal LoanAmount { get; set; }
    public int TenureMonths { get; set; }
    public required string Status { get; set; } = "Applied";
    public DateTime AppliedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedDate { get; set; }
    public int? ApprovedBy { get; set; }
    public string? Remarks { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public User Customer { get; set; } = null!;
    [ForeignKey(nameof(ApprovedBy))]
    public User? Approver { get; set; }
    [ForeignKey(nameof(LoanTypeId))]
    public LoanType LoanType { get; set; } = null!;
    public ICollection<EMI> EMIs { get; set; } = new List<EMI>();
}
