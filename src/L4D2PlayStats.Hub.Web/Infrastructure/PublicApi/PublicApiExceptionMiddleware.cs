namespace L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;

public class PublicApiExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception) when (!context.Response.HasStarted && (exception is not OperationCanceledException || !context.RequestAborted.IsCancellationRequested))
        {
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await PublicApiProblems.WriteAsync(context);
        }
    }
}
