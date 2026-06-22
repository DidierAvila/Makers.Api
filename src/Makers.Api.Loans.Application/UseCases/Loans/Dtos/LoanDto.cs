using Makers.Api.Domain.Entities.Loans;

namespace Makers.Api.Loans.Application.UseCases.Loans.Dtos;

public sealed class LoanDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
    public LoanStatus Status { get; set; }
    public string? ReviewComment { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public string? ReviewedByUserName { get; set; }
}
