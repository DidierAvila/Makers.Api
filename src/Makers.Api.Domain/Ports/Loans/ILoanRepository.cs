using Makers.Api.Domain.Entities.Loans;

namespace Makers.Api.Domain.Ports.Loans;

public interface ILoanRepository : IRepositoryBase<Loan>
{
    IQueryable<Loan> Query();
    IQueryable<Loan> QueryByUserId(Guid userId);
    Task<Loan?> GetWithDetailsAsync(Guid loanId, CancellationToken cancellationToken);
}
