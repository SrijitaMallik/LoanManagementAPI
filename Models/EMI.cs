using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.API.Models;

public class EMI
{
    [Key]
    public int EMIId { get; set; }
    public int LoanId { get; set; }
    public int InstallmentNumber { get; set; }
    public DateTime DueDate { get; set; }
    public decimal EMIAmount { get; set; }
    public bool IsPaid { get; set; } = false;
    public DateTime? PaidDate { get; set; }

    [ForeignKey(nameof(LoanId))]
    public LoanApplication LoanApplication { get; set; } = null!;
    public Payment? Payment { get; set; }
}
