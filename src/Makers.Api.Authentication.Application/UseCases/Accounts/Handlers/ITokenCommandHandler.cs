using Makers.Api.Domain.Entities.Authentication;

namespace Makers.Api.Authentication.Application.UseCases.Accounts.Handlers;

public interface ITokenCommandHandler
{
    Task<string> GetToken(User user, CancellationToken cancellationToken);
}
