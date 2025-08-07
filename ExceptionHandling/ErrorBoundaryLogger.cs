using Microsoft.AspNetCore.Components.Web;

namespace Kalender2025.ExceptionHandling;

public class CustomErrorBoundaryLogger : IErrorBoundaryLogger
{
    private readonly ILogger<CustomErrorBoundaryLogger> _logger;

    public CustomErrorBoundaryLogger(ILogger<CustomErrorBoundaryLogger> logger)
    {
        _logger = logger;
    }

    public ValueTask LogErrorAsync(Exception exception)
    {
        _logger.LogError(exception, "Unhandled exception in Blazor component: {Message}", exception.Message);
        return ValueTask.CompletedTask;
    }
}