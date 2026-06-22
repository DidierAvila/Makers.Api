using Makers.Api.Common.Errors;

namespace Makers.Api.Authentication.Application.Validation;

public interface IValidationService
{
    Task<Result> ValidateAsync<T>(
        T instance,
        string errorCode,
        string errorMessage,
        CancellationToken cancellationToken = default);
}
