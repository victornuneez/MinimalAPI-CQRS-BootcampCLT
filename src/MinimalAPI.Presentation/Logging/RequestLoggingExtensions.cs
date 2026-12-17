using Serilog;
using Serilog.Events;

namespace MinimalAPI.Presentation.Logging
{
    public static class RequestLoggingExtensions
    {
        public static IApplicationBuilder UseProductsRequestLogging(this IApplicationBuilder app)
        {
            return app.UseSerilogRequestLogging(options =>
            {
                options.GetLevel = (HttpContext, elapsed, exception) =>
                {
                    var statusCode = HttpContext.Response.StatusCode;

                    if (exception != null || statusCode >= 500)
                    {
                        return LogEventLevel.Error;
                    }

                    if (statusCode >= 400)
                    {
                        return LogEventLevel.Warning;
                    }

                    return LogEventLevel.Information;
                };
            });
        }

    }
}
