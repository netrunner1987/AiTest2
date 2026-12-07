using Microsoft.AspNetCore.Diagnostics;

namespace TenantHub.Api.Errors;

public sealed class AppExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not AppException appException)
            return false;

        httpContext.Response.StatusCode = appException.StatusCode;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = appException,
            ProblemDetails =
            {
                Status = appException.StatusCode,
                Title = appException.Title,
                Detail = appException.Message,
                Type = "https://tenanthub.local/errors/application"
            }
        });
    }
}
