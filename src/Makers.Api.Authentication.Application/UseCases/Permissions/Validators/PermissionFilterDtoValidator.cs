using Makers.Api.Authentication.Application.UseCases.Permissions.Dtos;
using Makers.Api.Authentication.Application.Validation;

namespace Makers.Api.Authentication.Application.UseCases.Permissions.Validators;

public sealed class PermissionFilterDtoValidator : PaginationRequestDtoValidator<PermissionFilterDto>
{
    public PermissionFilterDtoValidator()
        : base("name", "description", "status", "createdat")
    {
    }
}
