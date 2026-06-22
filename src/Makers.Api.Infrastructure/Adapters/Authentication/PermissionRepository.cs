using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports.Authentication;
using Makers.Api.Infrastructure.DbContexts;

namespace Makers.Api.Infrastructure.Adapters.Authentication;

public class PermissionRepository : RepositoryBase<Permission>, IPermissionRepository
{
    private readonly MakersDbContext _dbContext;

    public PermissionRepository(MakersDbContext context, ILogger<PermissionRepository> logger) : base(context, logger)
    {
        _dbContext = context;
    }

    public IQueryable<Permission> QueryWithDetails()
    {
        return _dbContext.Permissions
            .AsNoTracking()
            .Include(p => p.RolePermissions)
            .ThenInclude(rp => rp.Role);
    }
}
