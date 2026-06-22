using Makers.Api.Common.Errors;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports;

namespace Makers.Api.Authentication.Application.UseCases.Users.Commands;

public class DeleteUser
{
    private readonly IRepositoryBase<User> _userRepository;

    public DeleteUser(IRepositoryBase<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        // Find existing user
        var user = await _userRepository.Find(x => x.Id == id, cancellationToken);
        if (user == null)
            return Result.Failure(Error.NotFound("User.NotFound", "User not found"));

        await _userRepository.Delete(user, cancellationToken);
        return Result.Success();
    }
}
