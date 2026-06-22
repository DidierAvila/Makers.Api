using Microsoft.EntityFrameworkCore;
using Makers.Api.Common.Errors;
using Makers.Api.Common.Features.Pagination.Dtos;
using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Domain.Ports.Loans;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;
using Makers.Api.Loans.Application.UseCases.Loans.Mappings;

namespace Makers.Api.Loans.Application.UseCases.Loans.Queries;

public sealed class GetAllLoans(ILoanRepository loanRepository)
{
    private readonly ILoanRepository _loanRepository = loanRepository;

    public async Task<Result<PaginationResponseDto<LoanDto>>> HandleAsync(LoanFilterDto filter, CancellationToken cancellationToken)
    {
        filter ??= new LoanFilterDto();

        if (filter.MinAmount.HasValue && filter.MaxAmount.HasValue && filter.MinAmount > filter.MaxAmount)
        {
            return Result.Failure<PaginationResponseDto<LoanDto>>(Error.Validation("Loan.InvalidAmountRange", "El rango de monto es invalido."));
        }

        var query = _loanRepository.Query();

        if (filter.UserId.HasValue)
            query = query.Where(x => x.UserId == filter.UserId.Value);
        if (filter.Status.HasValue)
            query = query.Where(x => x.Status == filter.Status.Value);
        if (filter.MinAmount.HasValue)
            query = query.Where(x => x.Amount >= filter.MinAmount.Value);
        if (filter.MaxAmount.HasValue)
            query = query.Where(x => x.Amount <= filter.MaxAmount.Value);
        if (filter.TermMonths.HasValue)
            query = query.Where(x => x.TermMonths == filter.TermMonths.Value);
        if (filter.RequestedFrom.HasValue)
            query = query.Where(x => x.CreatedAt >= filter.RequestedFrom.Value);
        if (filter.RequestedTo.HasValue)
            query = query.Where(x => x.CreatedAt <= filter.RequestedTo.Value);

        query = ApplySorting(query, filter);

        var totalRecords = await query.CountAsync(cancellationToken);
        var items = await query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync(cancellationToken);

        var result = items.Select(x => x.ToDto()).ToPaginatedResult(filter.Page, filter.PageSize, totalRecords, filter.SortBy);
        return Result.Success(result);
    }

    private static IQueryable<Loan> ApplySorting(IQueryable<Loan> query, LoanFilterDto filter)
    {
        var sortBy = filter.SortBy?.Trim().ToLowerInvariant();
        return (sortBy, filter.SortDescending) switch
        {
            ("amount", true) => query.OrderByDescending(x => x.Amount),
            ("amount", false) => query.OrderBy(x => x.Amount),
            ("termmonths", true) => query.OrderByDescending(x => x.TermMonths),
            ("termmonths", false) => query.OrderBy(x => x.TermMonths),
            ("status", true) => query.OrderByDescending(x => x.Status),
            ("status", false) => query.OrderBy(x => x.Status),
            ("reviewedat", true) => query.OrderByDescending(x => x.ReviewedAt),
            ("reviewedat", false) => query.OrderBy(x => x.ReviewedAt),
            (_, true) => query.OrderByDescending(x => x.CreatedAt),
            _ => query.OrderBy(x => x.CreatedAt)
        };
    }
}
