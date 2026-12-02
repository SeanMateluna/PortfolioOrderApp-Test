using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace PortfolioOrderApp.Test.Infrastructure;

public sealed class ComplianceTraceMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ComplianceTraceMiddleware> _logger;

    public ComplianceTraceMiddleware(
        RequestDelegate next,
        ILogger<ComplianceTraceMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            _logger.LogInformation(
                "{Method} {Path} tomó {ElapsedMilliseconds} ms",
                context.Request.Method,
                context.Request.Path.Value,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
