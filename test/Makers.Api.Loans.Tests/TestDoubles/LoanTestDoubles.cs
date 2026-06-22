using System.Linq.Expressions;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Domain.Ports;
using Makers.Api.Domain.Ports.Loans;
using Makers.Api.Loans.Application.Cache;
using Makers.Api.Loans.Application.UseCases.Loans.Dtos;

namespace Makers.Api.Loans.Tests.TestDoubles;

internal sealed class InMemoryUserRepository(IEnumerable<User>? users = null) : IRepositoryBase<User>
{
    private readonly List<User> _users = users?.ToList() ?? [];

    public Task<IEnumerable<User>> GetAll(CancellationToken cancellationToken)
        => Task.FromResult<IEnumerable<User>>(_users.ToList());

    public Task<User?> GetByID(int id, CancellationToken cancellationToken)
        => Task.FromResult<User?>(null);

    public Task<User?> GetByID(Guid id, CancellationToken cancellationToken)
        => Task.FromResult(_users.FirstOrDefault(x => x.Id == id));

    public Task<User> Create(User entity, CancellationToken cancellationToken)
    {
        _users.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<User?> Delete(int id, CancellationToken cancellationToken)
        => Task.FromResult<User?>(null);

    public Task<User?> Delete(Guid id, CancellationToken cancellationToken)
    {
        var entity = _users.FirstOrDefault(x => x.Id == id);
        if (entity is not null)
        {
            _users.Remove(entity);
        }

        return Task.FromResult(entity);
    }

    public Task Delete(User entity, CancellationToken cancellationToken)
    {
        _users.Remove(entity);
        return Task.CompletedTask;
    }

    public Task Update(User entity, CancellationToken cancellationToken)
    {
        var index = _users.FindIndex(x => x.Id == entity.Id);
        if (index >= 0)
        {
            _users[index] = entity;
        }

        return Task.CompletedTask;
    }

    public Task<User?> Find(Expression<Func<User, bool>> expr, CancellationToken cancellationToken)
        => Task.FromResult(_users.AsQueryable().FirstOrDefault(expr));

    public Task<IEnumerable<User>?> Finds(Expression<Func<User, bool>> expr, CancellationToken cancellationToken)
        => Task.FromResult<IEnumerable<User>?>(_users.AsQueryable().Where(expr).ToList());
}

internal sealed class InMemoryLoanRepository(IEnumerable<Loan>? loans = null) : ILoanRepository
{
    private readonly List<Loan> _loans = loans?.ToList() ?? [];

    public Task<IEnumerable<Loan>> GetAll(CancellationToken cancellationToken)
        => Task.FromResult<IEnumerable<Loan>>(_loans.ToList());

    public Task<Loan?> GetByID(int id, CancellationToken cancellationToken)
        => Task.FromResult<Loan?>(null);

    public Task<Loan?> GetByID(Guid id, CancellationToken cancellationToken)
        => Task.FromResult(_loans.FirstOrDefault(x => x.Id == id));

    public Task<Loan> Create(Loan entity, CancellationToken cancellationToken)
    {
        _loans.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<Loan?> Delete(int id, CancellationToken cancellationToken)
        => Task.FromResult<Loan?>(null);

    public Task<Loan?> Delete(Guid id, CancellationToken cancellationToken)
    {
        var entity = _loans.FirstOrDefault(x => x.Id == id);
        if (entity is not null)
        {
            _loans.Remove(entity);
        }

        return Task.FromResult(entity);
    }

    public Task Delete(Loan entity, CancellationToken cancellationToken)
    {
        _loans.Remove(entity);
        return Task.CompletedTask;
    }

    public Task Update(Loan entity, CancellationToken cancellationToken)
    {
        var index = _loans.FindIndex(x => x.Id == entity.Id);
        if (index >= 0)
        {
            _loans[index] = entity;
        }

        return Task.CompletedTask;
    }

    public Task<Loan?> Find(Expression<Func<Loan, bool>> expr, CancellationToken cancellationToken)
        => Task.FromResult(_loans.AsQueryable().FirstOrDefault(expr));

    public Task<IEnumerable<Loan>?> Finds(Expression<Func<Loan, bool>> expr, CancellationToken cancellationToken)
        => Task.FromResult<IEnumerable<Loan>?>(_loans.AsQueryable().Where(expr).ToList());

    public IQueryable<Loan> Query()
        => _loans.AsQueryable();

    public IQueryable<Loan> QueryByUserId(Guid userId)
        => _loans.Where(x => x.UserId == userId).AsQueryable();

    public Task<Loan?> GetWithDetailsAsync(Guid loanId, CancellationToken cancellationToken)
        => Task.FromResult(_loans.FirstOrDefault(x => x.Id == loanId));
}

internal sealed class TrackingLoanCacheService : ILoanCacheService
{
    private readonly Dictionary<Guid, LoanDto> _loanCache = [];
    private readonly Dictionary<Guid, IReadOnlyCollection<LoanDto>> _userLoanCache = [];

    public List<Guid> RemovedLoanIds { get; } = [];
    public List<Guid> RemovedUserLoanIds { get; } = [];

    public bool TryGetLoan(Guid loanId, out LoanDto? loan)
    {
        var found = _loanCache.TryGetValue(loanId, out var cachedLoan);
        loan = cachedLoan;
        return found;
    }

    public void SetLoan(LoanDto loan)
        => _loanCache[loan.Id] = loan;

    public bool TryGetUserLoans(Guid userId, out IReadOnlyCollection<LoanDto>? loans)
    {
        var found = _userLoanCache.TryGetValue(userId, out var cachedLoans);
        loans = cachedLoans;
        return found;
    }

    public void SetUserLoans(Guid userId, IReadOnlyCollection<LoanDto> loans)
        => _userLoanCache[userId] = loans;

    public void RemoveLoan(Guid loanId)
    {
        RemovedLoanIds.Add(loanId);
        _loanCache.Remove(loanId);
    }

    public void RemoveUserLoans(Guid userId)
    {
        RemovedUserLoanIds.Add(userId);
        _userLoanCache.Remove(userId);
    }
}

internal static class LoanTestData
{
    public static User CreateUser(Guid? id = null, UserStatus status = UserStatus.Activo)
    {
        return new User
        {
            Id = id ?? Guid.NewGuid(),
            Name = "Usuario Test",
            Email = $"user-{Guid.NewGuid():N}@mail.com",
            UserTypeId = Guid.NewGuid(),
            ExtraData = "{}",
            Status = status,
            CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
        };
    }

    public static Loan CreateLoan(
        Guid? id = null,
        Guid? userId = null,
        LoanStatus status = LoanStatus.Pending,
        string userName = "Usuario Test")
    {
        var ownerId = userId ?? Guid.NewGuid();

        return new Loan
        {
            Id = id ?? Guid.NewGuid(),
            UserId = ownerId,
            Amount = 1500m,
            TermMonths = 12,
            Status = status,
            CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified),
            User = new User
            {
                Id = ownerId,
                Name = userName,
                Email = $"loan-{ownerId:N}@mail.com",
                UserTypeId = Guid.NewGuid(),
                ExtraData = "{}",
                Status = UserStatus.Activo,
                CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
            }
        };
    }
}
