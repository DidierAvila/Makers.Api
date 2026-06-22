﻿using Makers.Api.Common.Errors;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Domain.Ports;
using Makers.Api.Domain.Ports.Loans;
using Makers.Api.Loans.Application.Cache;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;
using Makers.Api.Loans.Application.UseCases.Loans.Mappings;

namespace Makers.Api.Loans.Application.UseCases.Loans.Commands;

public sealed class CreateLoanRequest(
    ILoanRepository loanRepository,
    IRepositoryBase<User> userRepository,
    ILoanCacheService loanCacheService)
{
    private readonly ILoanRepository _loanRepository = loanRepository;
    private readonly IRepositoryBase<User> _userRepository = userRepository;
    private readonly ILoanCacheService _loanCacheService = loanCacheService;

    public async Task<Result<LoanDto>> HandleAsync(Guid userId, CreateLoanDto request, CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty)
        {
            return Result.Failure<LoanDto>(Error.Unauthorized("Loan.UserRequired", "No fue posible identificar al usuario autenticado."));
        }

        if (request.Amount <= 0)
        {
            return Result.Failure<LoanDto>(Error.Validation("Loan.InvalidAmount", "El monto del prestamo debe ser mayor a cero."));
        }

        if (request.TermMonths <= 0)
        {
            return Result.Failure<LoanDto>(Error.Validation("Loan.InvalidTerm", "El plazo del prestamo debe ser mayor a cero."));
        }

        var user = await _userRepository.Find(x => x.Id == userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<LoanDto>(Error.NotFound("Loan.UserNotFound", "No se encontro el usuario solicitante."));
        }

        if (user.Status != UserStatus.Activo)
        {
            return Result.Failure<LoanDto>(Error.Forbidden("Loan.UserInactive", "Solo los usuarios activos pueden solicitar prestamos."));
        }

        var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

        var loan = new Loan
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Amount = decimal.Round(request.Amount, 2),
            TermMonths = request.TermMonths,
            Status = LoanStatus.Pending,
            CreatedAt = now
        };

        await _loanRepository.Create(loan, cancellationToken);
        _loanCacheService.RemoveUserLoans(userId);

        var createdLoan = await _loanRepository.GetWithDetailsAsync(loan.Id, cancellationToken) ?? loan;
        return Result.Success(createdLoan.ToDto());
    }
}
