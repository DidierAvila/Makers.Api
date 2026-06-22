using AutoMapper;
using Makers.Api.Authentication.Application.UseCases.Roles.Dtos;
using Makers.Api.Authentication.Application.UseCases.Users.Dtos;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Ports;
using Makers.Api.Domain.Ports.Authentication;

namespace Makers.Api.Authentication.Application.UseCases.Users.Queries;

public class GetUserById
{
    private readonly IRepositoryBase<User> _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IMapper _mapper;

    public GetUserById(IRepositoryBase<User> userRepository, IUserRoleRepository userRoleRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _mapper = mapper;
    }

    public async Task<UserDto?> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _userRepository.Find(x => x.Id == id, cancellationToken);
        if (user == null)
            return null;
        
        // Map Entity to DTO using AutoMapper
        var userDto = _mapper.Map<UserDto>(user);
        
        // Asignar el nombre del tipo de usuario
        userDto.UserTypeName = "userType?.Name";

        // Cargar roles del usuario
        userDto.Roles = await LoadUserRoles(user.Id, cancellationToken);
        
        return userDto;
    }

    private async Task<List<RoleDropdownDto>> LoadUserRoles(Guid userId, CancellationToken cancellationToken)
    {
        var userRoles = await _userRoleRepository.GetUserRolesWithDetailsAsync(userId, cancellationToken);
        return _mapper.Map<List<RoleDropdownDto>>(userRoles);
    }
}
