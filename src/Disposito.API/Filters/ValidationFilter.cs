using System.ComponentModel.DataAnnotations;
using Disposito.Domain.Architecture.Result;

namespace Disposito.API.Filters;

public static class ValidationFilter
{
    /// <summary>
    /// Validates every endpoint argument implementing IValidatableObject before the endpoint runs,
    /// answering with a BadRequest Error holding every validation message when any fails.
    /// </summary>
    public static EndpointFilterDelegate Create(
        EndpointFilterFactoryContext context,
        EndpointFilterDelegate next
    )
    {
        // Resolved once per endpoint at startup, so endpoints without such arguments skip the filter.
        var positions = context
            .MethodInfo.GetParameters()
            .Where(x => typeof(IValidatableObject).IsAssignableFrom(x.ParameterType))
            .Select(x => x.Position)
            .ToArray();

        if (positions.Length == 0)
            return next;

        return async invocationContext =>
        {
            List<ValidationResult> results = [];

            foreach (var position in positions)
            {
                if (invocationContext.Arguments[position] is not { } argument)
                    continue;

                var validationContext = new ValidationContext(
                    argument,
                    invocationContext.HttpContext.RequestServices,
                    null
                );

                Validator.TryValidateObject(
                    argument,
                    validationContext,
                    results,
                    validateAllProperties: true
                );
            }

            if (results.Count > 0)
                return TypedResults.BadRequest(
                    new Error(
                        results.Select(x => x.ErrorMessage ?? string.Empty),
                        ErrorType.BadRequest
                    )
                );

            return await next(invocationContext);
        };
    }
}
