using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.API.Models;

public class User
{
    [Key]
    public int UserId { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
}
