using AutoMapper;
using Makers.Api.Authentication.Application.UseCases.Permissions.Dtos;
using Makers.Api.Common.Errors;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports;

namespace Makers.Api.Authentication.Application.UseCases.Permissions.Commands;

public class CreatePermission
{
    private readonly IRepositoryBase<Permission> _permissionRepository;
    private readonly IMapper _mapper;

    public CreatePermission(IRepositoryBase<Permission> permissionRepository, IMapper mapper)
    {
        _permissionRepository = permissionRepository;
        _mapper = mapper;
    }

    public async Task<Result<PermissionDto>> HandleAsync(CreatePermissionDto createPermissionDto, CancellationToken cancellationToken)
    {
        // Validate that the name doesn't already exist
        var existingPermission = await _permissionRepository.Find(x => x.Name == createPermissionDto.Name, cancellationToken);
        if (existingPermission != null)
            return Result.Failure<PermissionDto>(Error.Conflict("Permission.NameExists", "A Permission with this name already exists"));

        // Map DTO to Entity using AutoMapper
        var permission = _mapper.Map<Permission>(createPermissionDto);

        // Create the Permission
        await _permissionRepository.Create(permission, cancellationToken);

        // Map Entity back to DTO for return
        return Result.Success(_mapper.Map<PermissionDto>(permission));
    }
}
