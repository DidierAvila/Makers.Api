using Makers.Api.Authentication.Application.UseCases.Accounts.Dtos;
using Makers.Api.Authentication.Application.UseCases.Users.Dtos;
using Makers.Api.Common.Errors;

namespace Makers.Api.Authentication.Application.UseCases.Accounts.Handlers;

public interface IAccountsCommandHandler
{
    Task<Result<LoginResponseDto>> Login(LoginRequestDto autorizacion, CancellationToken cancellationToken);
    Task<Result> ChangePassword(Guid userId, ChangePasswordDto changePasswordDto, CancellationToken cancellationToken);
}