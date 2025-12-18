namespace UserManagementAPI.Middleware;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
        => builder.UseMiddleware<ExceptionHandlingMiddleware>();

    public static IApplicationBuilder UseJwtAuthentication(this IApplicationBuilder builder)
        => builder.UseMiddleware<JwtAuthenticationMiddleware>();

    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        => builder.UseMiddleware<RequestLoggingMiddleware>();
}