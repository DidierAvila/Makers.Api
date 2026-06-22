using Makers.Api.Loans.Application.UseCases.Loans.Dtos;

namespace Makers.Api.Loans.Application.Cache;

public interface ILoanCacheService
{
    bool TryGetLoan(Guid loanId, out LoanDto? loan);
    void SetLoan(LoanDto loan);
    bool TryGetUserLoans(Guid userId, out IReadOnlyCollection<LoanDto>? loans);
    void SetUserLoans(Guid userId, IReadOnlyCollection<LoanDto> loans);
    void RemoveLoan(Guid loanId);
    void RemoveUserLoans(Guid userId);
}
