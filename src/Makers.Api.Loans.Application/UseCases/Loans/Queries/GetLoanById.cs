using Makers.Api.Common.Errors;
using Makers.Api.Domain.Ports.Loans;
using Makers.Api.Loans.Application.Cache;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;
using Makers.Api.Loans.Application.UseCases.Loans.Mappings;

namespace Makers.Api.Loans.Application.UseCases.Loans.Queries;

public sealed class GetLoanById(ILoanRepository loanRepository, ILoanCacheService loanCacheService)
{
    private readonly ILoanRepository _loanRepository = loanRepository;
    private readonly ILoanCacheService _loanCacheService = loanCacheService;

    public async Task<Result<LoanDto>> HandleAsync(Guid loanId, Guid requestedByUserId, bool canReviewLoans, CancellationToken cancellationToken)
    {
        if (loanId == Guid.Empty)
        {
            return Result.Failure<LoanDto>(Error.Validation("Loan.IdRequired", "El identificador del prestamo es obligatorio."));
        }

        if (requestedByUserId == Guid.Empty)
        {
            return Result.Failure<LoanDto>(Error.Unauthorized("Loan.UserRequired", "No fue posible identificar al usuario autenticado."));
        }

        if (_loanCacheService.TryGetLoan(loanId, out var cachedLoan) && cachedLoan is not null)
        {
            return ValidateAccess(cachedLoan, requestedByUserId, canReviewLoans)
                ? Result.Success(cachedLoan)
                : Result.Failure<LoanDto>(Error.Forbidden("Loan.Forbidden", "No tienes permisos para consultar este prestamo."));
        }

        var loan = await _loanRepository.GetWithDetailsAsync(loanId, cancellationToken);
        if (loan is null)
        {
            return Result.Failure<LoanDto>(Error.NotFound("Loan.NotFound", "No se encontro el prestamo solicitado."));
        }

        var loanDto = loan.ToDto();
        if (!ValidateAccess(loanDto, requestedByUserId, canReviewLoans))
        {
            return Result.Failure<LoanDto>(Error.Forbidden("Loan.Forbidden", "No tienes permisos para consultar este prestamo."));
        }

        _loanCacheService.SetLoan(loanDto);
        return Result.Success(loanDto);
    }

    private static bool ValidateAccess(LoanDto loan, Guid requestedByUserId, bool canReviewLoans)
        => canReviewLoans || loan.UserId == requestedByUserId;
}
