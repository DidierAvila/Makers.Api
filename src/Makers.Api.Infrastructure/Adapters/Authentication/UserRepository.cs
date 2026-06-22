using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports.Authentication;
using Makers.Api.Infrastructure.DbContexts;

namespace Makers.Api.Infrastructure.Adapters.Authentication;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    private readonly MakersDbContext _dbContext;

    public UserRepository(MakersDbContext context, ILogger<UserRepository> logger) : base(context, logger)
    {
        _dbContext = context;
    }

    public IQueryable<User> QueryWithDetails()
    {
        return _dbContext.Users
            .AsNoTracking()
            .Include(u => u.UserType)
            .Include(u => u.Roles);
    }
}
