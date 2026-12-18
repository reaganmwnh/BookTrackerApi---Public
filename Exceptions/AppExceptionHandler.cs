using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.Exceptions
{
    public class AppExceptionHandler : IExceptionHandler
    {
        private ILogger<AppExceptionHandler> _logger;
        private readonly IProblemDetailsService _problemDetailsService;

        public AppExceptionHandler(ILogger<AppExceptionHandler> logger, IProblemDetailsService problemDetailsService)
        {
            _logger = logger;
            _problemDetailsService = problemDetailsService;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
        {
            var (status, title) = exception switch
            {
                UserProfileNotFoundException => (StatusCodes.Status403Forbidden, exception.Message),
                UserNotAuthenticatedException => (StatusCodes.Status401Unauthorized, "Not Logged In"),
                UserSettingsNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                BookNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                ReviewNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                IsbnInvalidException => (StatusCodes.Status400BadRequest, exception.Message),
                BookInvalidDataException => (StatusCodes.Status400BadRequest, exception.Message),
                ReviewInvalidDataException => (StatusCodes.Status400BadRequest, exception.Message),
                IsbnServiceUnavailableException => (StatusCodes.Status502BadGateway, exception.Message),
                _ => (0, ""),
              
            };
            if (status == 0) return false;

            if (status >= 500)
            {
                _logger.LogError(exception, "Request {Path} failed with {Status}", context.Request.Path, status);
            }
            else
            {
                _logger.LogInformation("{Reason} Request {Path} returned {Status}", exception.Message, context.Request.Path, status);
            }
            context.Response.StatusCode = status;
            var result = await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                Exception = exception,
                ProblemDetails = new ProblemDetails { Status = status, Title = title }
            });
           
            return result;
        }
    }
}
