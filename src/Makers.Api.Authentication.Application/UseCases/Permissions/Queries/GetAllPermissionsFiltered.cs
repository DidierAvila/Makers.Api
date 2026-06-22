using Makers.Api.Authentication.Application.UseCases.Permissions.Dtos;
using Makers.Api.Common.Features.Pagination;
using Makers.Api.Common.Features.Pagination.Dtos;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports.Authentication;

namespace Makers.Api.Authentication.Application.UseCases.Permissions.Queries;

public class GetAllPermissionsFiltered
{
    private readonly IPermissionRepository _permissionRepository;
    private readonly IPaginationServiceBase<Permission, PermissionListResponseDto, PermissionFilterDto> _paginationService;

    public GetAllPermissionsFiltered(
        IPermissionRepository permissionRepository,
        IPaginationServiceBase<Permission, PermissionListResponseDto, PermissionFilterDto> paginationService)
        => (_permissionRepository, _paginationService) = (permissionRepository, paginationService);

    public async Task<PaginationResponseDto<PermissionListResponseDto>> GetPermissionsFiltered(PermissionFilterDto filter, CancellationToken cancellationToken)
    {
        var baseQuery = _permissionRepository.QueryWithDetails();
        return await _paginationService.GetPaginatedAsync(baseQuery, filter, cancellationToken);
    }
}
