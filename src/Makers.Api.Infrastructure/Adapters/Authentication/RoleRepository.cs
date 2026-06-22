using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports.Authentication;
using Makers.Api.Infrastructure.DbContexts;

namespace Makers.Api.Infrastructure.Adapters.Authentication;

public class RoleRepository : RepositoryBase<Role>, IRoleRepository
{
    private readonly MakersDbContext _dbContext;

    public RoleRepository(MakersDbContext context, ILogger<RoleRepository> logger) : base(context, logger)
    {
        _dbContext = context;
    }

    public IQueryable<Role> QueryWithDetails()
    {
        return _dbContext.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .Include(r => r.Users)
            .AsQueryable();
    }
}
