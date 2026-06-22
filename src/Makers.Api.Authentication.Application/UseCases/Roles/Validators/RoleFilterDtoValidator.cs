using Makers.Api.Authentication.Application.UseCases.Roles.Dtos;
using Makers.Api.Authentication.Application.Validation;

namespace Makers.Api.Authentication.Application.UseCases.Roles.Validators;

public sealed class RoleFilterDtoValidator : PaginationRequestDtoValidator<RoleFilterDto>
{
    public RoleFilterDtoValidator()
        : base("name", "description", "status", "createdat")
    {
    }
}
