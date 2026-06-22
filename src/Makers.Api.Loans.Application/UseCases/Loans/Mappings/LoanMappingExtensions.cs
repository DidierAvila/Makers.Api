using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;

namespace Makers.Api.Loans.Application.UseCases.Loans.Mappings;

internal static class LoanMappingExtensions
{
    public static LoanDto ToDto(this Loan loan)
    {
        return new LoanDto
        {
            Id = loan.Id,
            UserId = loan.UserId,
            UserName = loan.User?.Name,
            UserEmail = loan.User?.Email,
            Amount = loan.Amount,
            TermMonths = loan.TermMonths,
            Status = loan.Status,
            ReviewComment = loan.ReviewComment,
            RequestedAt = loan.CreatedAt,
            ReviewedAt = loan.ReviewedAt,
            ReviewedByUserId = loan.ReviewedByUserId,
            ReviewedByUserName = loan.ReviewedByUser?.Name
        };
    }
}
