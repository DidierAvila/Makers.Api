using AutoMapper;
using Makers.Api.Authentication.Application.UseCases.RolePermissions.Dtos;
using Makers.Api.Common.Errors;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports.Authentication;

namespace Makers.Api.Authentication.Application.UseCases.RolePermissions.Commands;

public class CreateRolePermission
{
    private readonly IRolePermissionRepository _rolePermissionRepository;
    private readonly IMapper _mapper;

    public CreateRolePermission(IRolePermissionRepository rolePermissionRepository, IMapper mapper)
    {
        _rolePermissionRepository = rolePermissionRepository;
        _mapper = mapper;
    }

    public async Task<Result<RolePermissionDto>> HandleAsync(CreateRolePermissionDto request, CancellationToken cancellationToken = default)
    {
        // Verificar si ya existe la asignación
        var exists = await _rolePermissionRepository.ExistsAsync(request.RoleId, request.PermissionId, cancellationToken);
        if (exists)
        {
            return Result.Failure<RolePermissionDto>(Error.Conflict("RolePermission.AlreadyExists", "El permiso ya está asignado a este rol"));
        }

        var entity = _mapper.Map<RolePermission>(request);

        var createdEntity = await _rolePermissionRepository.Create(entity, cancellationToken);
        return Result.Success(_mapper.Map<RolePermissionDto>(createdEntity));
    }
}
