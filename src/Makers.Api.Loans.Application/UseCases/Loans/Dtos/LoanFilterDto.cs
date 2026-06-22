using Makers.Api.Common.Features.Pagination.Dtos;
using Makers.Api.Domain.Entities.Loans;

namespace Makers.Api.Loans.Application.UseCases.Loans.Dtos;

public sealed class LoanFilterDto : PaginationRequestDto
{
    public Guid? UserId { get; set; }
    public LoanStatus? Status { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public int? TermMonths { get; set; }
    public DateTime? RequestedFrom { get; set; }
    public DateTime? RequestedTo { get; set; }
}
