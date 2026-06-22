namespace Makers.Api.Loans.Application.UseCases.Loans.Dtos;

public sealed class CreateLoanDto
{
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
}
