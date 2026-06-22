using Makers.Api.Domain.Entities.Authentication;

namespace Makers.Api.Domain.Ports.Authentication;

public interface IUserRepository : IRepositoryBase<User>
{
    IQueryable<User> QueryWithDetails();
}
