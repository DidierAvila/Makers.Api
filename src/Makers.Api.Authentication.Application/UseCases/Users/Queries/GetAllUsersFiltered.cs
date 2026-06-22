using Makers.Api.Authentication.Application.UseCases.Users.Dtos;
using Makers.Api.Common.Features.Pagination;
using Makers.Api.Common.Features.Pagination.Dtos;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports.Authentication;

namespace Makers.Api.Authentication.Application.UseCases.Users.Queries;

public class GetAllUsersFiltered
{
    private readonly IUserRepository _userRepository;
    private readonly IPaginationServiceBase<User, UserBasicDto, UserFilterDto> _paginationService;

    public GetAllUsersFiltered(
        IUserRepository userRepository,
        IPaginationServiceBase<User, UserBasicDto, UserFilterDto> paginationService)
        => (_userRepository, _paginationService) = (userRepository, paginationService);

    public async Task<PaginationResponseDto<UserBasicDto>> HandleAsync(UserFilterDto filter, CancellationToken cancellationToken = default)
    {
        var baseQuery = _userRepository.QueryWithDetails();
        return await _paginationService.GetPaginatedAsync(baseQuery, filter, cancellationToken);
    }
}
