using Microsoft.EntityFrameworkCore;
using Makers.Api.Common.Errors;
using Makers.Api.Domain.Ports.Loans;
using Makers.Api.Loans.Application.Cache;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;
using Makers.Api.Loans.Application.UseCases.Loans.Mappings;

namespace Makers.Api.Loans.Application.UseCases.Loans.Queries;

public sealed class GetMyLoans(ILoanRepository loanRepository, ILoanCacheService loanCacheService)
{
    private readonly ILoanRepository _loanRepository = loanRepository;
    private readonly ILoanCacheService _loanCacheService = loanCacheService;

    public async Task<Result<IReadOnlyCollection<LoanDto>>> HandleAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty)
        {
            return Result.Failure<IReadOnlyCollection<LoanDto>>(Error.Unauthorized("Loan.UserRequired", "No fue posible identificar al usuario autenticado."));
        }

        if (_loanCacheService.TryGetUserLoans(userId, out var cachedLoans) && cachedLoans is not null)
        {
            return Result.Success(cachedLoans);
        }

        var loans = await _loanRepository.QueryByUserId(userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        var result = loans
            .Select(x => x.ToDto())
            .ToList();

        _loanCacheService.SetUserLoans(userId, result);
        return Result.Success<IReadOnlyCollection<LoanDto>>(result);
    }
}
