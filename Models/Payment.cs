using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.API.Models;

public class Payment
{
    [Key]
    public int PaymentId { get; set; }
    public int EMIId { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime PaymentDate { get; set; }
    public required string PaymentMode { get; set; }

    [ForeignKey(nameof(EMIId))]
    public EMI EMI { get; set; } = null!;
}
