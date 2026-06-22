using Makers.Api.Authentication.Application.UseCases.Roles.Dtos;
using Makers.Api.Common.Features.Pagination;
using Makers.Api.Common.Features.Pagination.Dtos;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports.Authentication;

namespace Makers.Api.Authentication.Application.UseCases.Roles.Queries;

public class GetAllRolesFiltered
{
    private readonly IRoleRepository _roleRepository;
    private readonly IPaginationServiceBase<Role, RoleListResponseDto, RoleFilterDto> _paginationService;

    public GetAllRolesFiltered(
        IRoleRepository roleRepository,
        IPaginationServiceBase<Role, RoleListResponseDto, RoleFilterDto> paginationService)
        => (_roleRepository, _paginationService) = (roleRepository, paginationService);

    public async Task<PaginationResponseDto<RoleListResponseDto>> GetRolesFiltered(RoleFilterDto filter, CancellationToken cancellationToken)
    {
        var basequery = _roleRepository.QueryWithDetails();
        return await _paginationService.GetPaginatedAsync(basequery, filter, cancellationToken);
    }
}
