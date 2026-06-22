using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Domain.Ports.Loans;
using Makers.Api.Infrastructure.DbContexts;

namespace Makers.Api.Infrastructure.Adapters.Loans;

public sealed class LoanRepository(MakersDbContext context, ILogger<LoanRepository> logger)
    : RepositoryBase<Loan>(context, logger), ILoanRepository
{
    private readonly MakersDbContext _dbContext = context;

    public IQueryable<Loan> Query()
    {
        return _dbContext.Loans
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.ReviewedByUser);
    }

    public IQueryable<Loan> QueryByUserId(Guid userId)
    {
        return Query()
            .Where(x => x.UserId == userId);
    }

    public Task<Loan?> GetWithDetailsAsync(Guid loanId, CancellationToken cancellationToken)
    {
        return Query()
            .FirstOrDefaultAsync(x => x.Id == loanId, cancellationToken);
    }
}
