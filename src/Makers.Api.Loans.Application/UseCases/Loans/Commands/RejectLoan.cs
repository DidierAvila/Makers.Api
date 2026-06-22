using Makers.Api.Common.Errors;
using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Domain.Ports.Loans;
using Makers.Api.Loans.Application.Cache;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;
using Makers.Api.Loans.Application.UseCases.Loans.Mappings;

namespace Makers.Api.Loans.Application.UseCases.Loans.Commands;

public sealed class RejectLoan(ILoanRepository loanRepository, ILoanCacheService loanCacheService)
{
    private readonly ILoanRepository _loanRepository = loanRepository;
    private readonly ILoanCacheService _loanCacheService = loanCacheService;

    public async Task<Result<LoanDto>> HandleAsync(Guid loanId, Guid reviewedByUserId, string? comment, CancellationToken cancellationToken)
    {
        if (loanId == Guid.Empty)
        {
            return Result.Failure<LoanDto>(Error.Validation("Loan.IdRequired", "El identificador del prestamo es obligatorio."));
        }

        if (reviewedByUserId == Guid.Empty)
        {
            return Result.Failure<LoanDto>(Error.Unauthorized("Loan.ReviewerRequired", "No fue posible identificar al usuario revisor."));
        }

        if (string.IsNullOrWhiteSpace(comment))
        {
            return Result.Failure<LoanDto>(Error.Validation("Loan.RejectionCommentRequired", "Debes indicar el motivo del rechazo del prestamo."));
        }

        var loan = await _loanRepository.GetByID(loanId, cancellationToken);
        if (loan is null)
        {
            return Result.Failure<LoanDto>(Error.NotFound("Loan.NotFound", "No se encontro el prestamo solicitado."));
        }

        if (loan.Status != LoanStatus.Pending)
        {
            return Result.Failure<LoanDto>(Error.Conflict("Loan.AlreadyReviewed", "Solo se pueden rechazar prestamos pendientes."));
        }

        var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

        loan.Status = LoanStatus.Rejected;
        loan.ReviewComment = comment.Trim();
        loan.ReviewedAt = now;
        loan.ReviewedByUserId = reviewedByUserId;
        loan.UpdatedAt = now;

        await _loanRepository.Update(loan, cancellationToken);
        _loanCacheService.RemoveLoan(loan.Id);
        _loanCacheService.RemoveUserLoans(loan.UserId);

        var updatedLoan = await _loanRepository.GetWithDetailsAsync(loan.Id, cancellationToken) ?? loan;
        return Result.Success(updatedLoan.ToDto());
    }
}
