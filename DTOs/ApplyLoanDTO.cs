namespace LoanManagementSystem.API.DTOs;

public class ApplyLoanDTO
{
    public int LoanTypeId { get; set; }
    public decimal LoanAmount { get; set; }
    public int TenureMonths { get; set; }
}
