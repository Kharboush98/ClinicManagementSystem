using Microsoft.AspNetCore.Diagnostics;

namespace ClinicManagement.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var res = exception is AppException appEx
                            ? Results.Problem(appEx.Message, httpContext.Request.Path, appEx.StatusCode)
                            : Results.Problem("An unexpected error occurred", httpContext.Request.Path, StatusCodes.Status500InternalServerError);

            await res.ExecuteAsync(httpContext);
            return true;
        }
    }
}
