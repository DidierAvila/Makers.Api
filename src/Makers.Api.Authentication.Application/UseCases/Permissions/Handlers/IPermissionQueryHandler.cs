using Makers.Api.Authentication.Application.UseCases.Permissions.Dtos;
using Makers.Api.Common.Features.Pagination.Dtos;
using Makers.Api.Common.Errors;

namespace Makers.Api.Authentication.Application.UseCases.Permissions.Handlers;

public interface IPermissionQueryHandler
{
    Task<Result<PermissionDto>> GetPermissionById(Guid id, CancellationToken cancellationToken);
    Task<Result<IEnumerable<PermissionDto>>> GetAllPermissions(CancellationToken cancellationToken);
    Task<Result<IEnumerable<PermissionDto>>> GetActivePermissions(CancellationToken cancellationToken);
    Task<Result<IEnumerable<PermissionSummaryDto>>> GetPermissionsSummary(CancellationToken cancellationToken);
    Task<Result<PaginationResponseDto<PermissionListResponseDto>>> GetAllPermissionsFiltered(PermissionFilterDto filter, CancellationToken cancellationToken);
    Task<Result<IEnumerable<PermissionDropdownDto>>> GetPermissionsForDropdown(CancellationToken cancellationToken);
}