using Makers.Api.Domain.Entities.Authentication;

namespace Makers.Api.Domain.Ports.Authentication;

public interface IPermissionRepository : IRepositoryBase<Permission>
{
    IQueryable<Permission> QueryWithDetails();
}
