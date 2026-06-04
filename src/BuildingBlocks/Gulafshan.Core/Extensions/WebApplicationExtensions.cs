using Gulafshan.Core.Middleware;
using Microsoft.AspNetCore.Builder;

namespace Gulafshan.Core.Extensions;

public static class WebApplicationExtensions
{
    public static IApplicationBuilder UseGulafashanCore(this IApplicationBuilder app)
    {
        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
        return app;
    }
}
