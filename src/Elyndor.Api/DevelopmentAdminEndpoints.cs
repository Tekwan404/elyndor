using Elyndor.Application;
using Elyndor.Domain;

namespace Elyndor.Api;

public static class DevelopmentAdminEndpoints
{
    public static void MapDevelopmentAdminEndpoints(this WebApplication app)
    {
        var admin = app.MapGroup("/api/admin").RequireAuthorization();
        admin.MapGet("/state", (IDevelopmentAdminService service, ICurrentUserAccessor user, CancellationToken ct) =>
            service.GetStateAsync(user.UserId, ct));
        admin.MapPost("/level/{level:int}", (int level, IDevelopmentAdminService service, ICurrentUserAccessor user, CancellationToken ct) =>
            service.SetLevelAsync(user.UserId, level, ct));
        admin.MapPost("/gold/{gold:long}", (long gold, IDevelopmentAdminService service, ICurrentUserAccessor user, CancellationToken ct) =>
            service.SetGoldAsync(user.UserId, gold, ct));
        admin.MapPost("/class/{characterClass}", (CharacterClass characterClass, IDevelopmentAdminService service, ICurrentUserAccessor user, CancellationToken ct) =>
            service.SetClassAsync(user.UserId, characterClass, ct));
        admin.MapPost("/class-selection/reset", (IDevelopmentAdminService service, ICurrentUserAccessor user, CancellationToken ct) =>
            service.ResetClassSelectionAsync(user.UserId, ct));
        admin.MapPost("/heal", (IDevelopmentAdminService service, ICurrentUserAccessor user, CancellationToken ct) =>
            service.HealAsync(user.UserId, ct));
        admin.MapPost("/reset", (IDevelopmentAdminService service, ICurrentUserAccessor user, CancellationToken ct) =>
            service.ResetAsync(user.UserId, ct));
    }
}
