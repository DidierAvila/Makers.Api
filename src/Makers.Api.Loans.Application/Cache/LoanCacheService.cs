using Microsoft.Extensions.Caching.Memory;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;

namespace Makers.Api.Loans.Application.Cache;

public sealed class LoanCacheService(IMemoryCache memoryCache) : ILoanCacheService
{
    private static readonly TimeSpan LoanExpiration = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan UserLoansExpiration = TimeSpan.FromMinutes(2);
    private readonly IMemoryCache _memoryCache = memoryCache;

    public bool TryGetLoan(Guid loanId, out LoanDto? loan)
        => _memoryCache.TryGetValue(GetLoanKey(loanId), out loan);

    public void SetLoan(LoanDto loan)
        => _memoryCache.Set(GetLoanKey(loan.Id), loan, LoanExpiration);

    public bool TryGetUserLoans(Guid userId, out IReadOnlyCollection<LoanDto>? loans)
        => _memoryCache.TryGetValue(GetUserLoansKey(userId), out loans);

    public void SetUserLoans(Guid userId, IReadOnlyCollection<LoanDto> loans)
        => _memoryCache.Set(GetUserLoansKey(userId), loans, UserLoansExpiration);

    public void RemoveLoan(Guid loanId)
        => _memoryCache.Remove(GetLoanKey(loanId));

    public void RemoveUserLoans(Guid userId)
        => _memoryCache.Remove(GetUserLoansKey(userId));

    private static string GetLoanKey(Guid loanId) => $"loan:{loanId}";

    private static string GetUserLoansKey(Guid userId) => $"loan:user:{userId}";
}
