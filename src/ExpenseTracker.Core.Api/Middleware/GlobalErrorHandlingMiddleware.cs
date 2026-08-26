// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Exceptions;

namespace ExpenseTracker.Core.Api.Middleware;

public class GlobalErrorHandlingMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<GlobalErrorHandlingMiddleware> logger;

    public GlobalErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalErrorHandlingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await this.next(context);
        }
        catch (ValidationException validationException)
        {
            this.logger.LogError(validationException, validationException.Message);
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            await context.Response.WriteAsJsonAsync(new
            {
                ErrorMessage = validationException.Message,
                Errors = validationException.Data
            });
        }
        catch (NotFoundException notFoundException)
        {
            this.logger.LogError(notFoundException, notFoundException.Message);
            context.Response.StatusCode = StatusCodes.Status404NotFound;

            await context.Response.WriteAsJsonAsync(new
            {
                ErrorMessage = notFoundException.Message
            });
        }
        catch (ServiceException serviceException)
        {
            this.logger.LogError(serviceException, serviceException.Message);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(new
            {
                ErrorMessage = serviceException.Message
            });
        }
        catch (NotImplementedException notImplementedException)
        {
            this.logger.LogError(notImplementedException, notImplementedException.Message);
            context.Response.StatusCode = StatusCodes.Status501NotImplemented;

            await context.Response.WriteAsJsonAsync(new
            {
                ErrorMessage = notImplementedException.Message
            });
        }
    }
}
