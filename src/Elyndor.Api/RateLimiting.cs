using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Elyndor.Api;

public static class RateLimitPolicies
{
    public const string Api = "api";
    public const string Combat = "combat";
    public const string Economy = "economy";

    public static IServiceCollection AddElyndorRateLimiting(
        this IServiceCollection services, IConfiguration configuration) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString();
                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    title = "Слишком много запросов",
                    detail = "Действия выполняются слишком быстро. Подождите несколько секунд.",
                    status = StatusCodes.Status429TooManyRequests
                }, cancellationToken);
            };

            AddFixedWindowPolicy(options, Api,
                configuration.GetValue("RateLimiting:Api:PermitLimit", 120), TimeSpan.FromMinutes(1));
            AddFixedWindowPolicy(options, Combat,
                configuration.GetValue("RateLimiting:Combat:PermitLimit", 20), TimeSpan.FromSeconds(10));
            AddFixedWindowPolicy(options, Economy,
                configuration.GetValue("RateLimiting:Economy:PermitLimit", 12), TimeSpan.FromMinutes(1));
        });

    private static void AddFixedWindowPolicy(
        RateLimiterOptions options, string policyName, int permitLimit, TimeSpan window) =>
        options.AddPolicy(policyName, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: GetPartitionKey(httpContext),
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    private static string GetPartitionKey(HttpContext context) =>
        context.User.FindFirstValue(ClaimTypes.NameIdentifier) is { Length: > 0 } userId
            ? $"user:{userId}"
            : $"ip:{context.Connection.RemoteIpAddress}";
}
