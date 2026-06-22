using Makers.Api.Authentication.Application.UseCases.Users.Dtos;
using Makers.Api.Common.Features.Pagination.Dtos;
using Makers.Api.Common.Errors;

namespace Makers.Api.Authentication.Application.UseCases.Users.Handlers
{
    public interface IUserQueryHandler
    {
        Task<Result<UserDto>> GetUserById(Guid id, CancellationToken cancellationToken);
        Task<Result<IEnumerable<UserDto>>> GetAllUsers(CancellationToken cancellationToken);
        Task<Result<IEnumerable<UserBasicDto>>> GetAllUsersBasic(CancellationToken cancellationToken);
        Task<Result<PaginationResponseDto<UserBasicDto>>> GetAllUsersFiltered(UserFilterDto filter, CancellationToken cancellationToken);
        Task<UserMeResponseDto> GetUserMe(Guid userId, CancellationToken cancellationToken);
    }
}
