using Makers.Api.Domain.Entities.Authentication;

namespace Makers.Api.Domain.Ports.Authentication;

public interface IRoleRepository : IRepositoryBase<Role>
{
    IQueryable<Role> QueryWithDetails();
}
