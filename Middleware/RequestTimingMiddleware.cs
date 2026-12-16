using System.Diagnostics;

namespace WebBanHang.Middleware;

public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        await next(context);
        sw.Stop();

        var elapsed = sw.ElapsedMilliseconds;
        var path = context.Request.Path;
        var status = context.Response.StatusCode;

        if (elapsed > 500)
        {
            logger.LogWarning("Slow request {Method} {Path} -> {Status} in {ElapsedMs} ms",
                context.Request.Method, path, status, elapsed);
        }
        else
        {
            logger.LogInformation("Request {Method} {Path} -> {Status} in {ElapsedMs} ms",
                context.Request.Method, path, status, elapsed);
        }
    }
}
