using System.ComponentModel.DataAnnotations.Schema;
using Makers.Api.Domain.Entities.Authentication;

namespace Makers.Api.Domain.Entities.Loans;

[Table(name: "loans", Schema = "loan")]
public class Loan : BaseEntity
{
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
    public LoanStatus Status { get; set; }
    public string? ReviewComment { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public User? User { get; set; }
    public User? ReviewedByUser { get; set; }
}
