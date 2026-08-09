using Elyndor.Application;
using Elyndor.Domain;

namespace Elyndor.Api;

public static class Endpoints
{
    public static void MapElyndorEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api").RequireAuthorization().RequireRateLimiting(RateLimitPolicies.Api);

        api.MapGet("/character", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetCharacterAsync(user.UserId, ct));
        api.MapGet("/classes", (IGameService game, CancellationToken ct) => game.GetClassesAsync(ct));
        api.MapPost("/character/class", (SelectClassRequest request, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.SelectClassAsync(user.UserId, request.Class, ct));
        api.MapGet("/skills", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetSkillsAsync(user.UserId, ct));
        api.MapGet("/talents", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetTalentsAsync(user.UserId, ct));
        api.MapPost("/talents/{talentId}", (string talentId, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.LearnTalentAsync(user.UserId, talentId, ct));
        api.MapPost("/talents/specialization", (SelectSpecializationRequest request, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.SelectSpecializationAsync(user.UserId, request.Specialization, ct));
        api.MapGet("/talents/reset-quote", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetTalentResetQuoteAsync(user.UserId, ct));
        api.MapPost("/talents/reset", (ResetTalentsRequest request, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.ResetTalentsAsync(user.UserId, request, ct));

        var world = api.MapGroup("/world");
        world.MapGet("/locations", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetWorldAsync(user.UserId, ct));
        world.MapPost("/travel/{locationId}", (string locationId, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.TravelAsync(user.UserId, locationId, ct));
        world.MapPost("/recover", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.RecoverAsync(user.UserId, ct));
        world.MapGet("/recover/quote", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetRecoveryQuoteAsync(user.UserId, ct));

        var combat = api.MapGroup("/combat").RequireRateLimiting(RateLimitPolicies.Combat);
        combat.MapPost("/hunt", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.StartHuntAsync(user.UserId, ct));
        combat.MapPost("/boss", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.StartBossAsync(user.UserId, ct));
        combat.MapPost("/encounters/{encounterId:guid}/actions/{action}", (Guid encounterId, CombatAction action, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.ActAsync(user.UserId, encounterId, action, ct));
        combat.MapPost("/encounters/{encounterId:guid}/skills/{skillId}", (Guid encounterId, string skillId, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.UseSkillAsync(user.UserId, encounterId, skillId, ct));
        combat.MapPost("/encounters/{encounterId:guid}/flee", (Guid encounterId, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.FleeAsync(user.UserId, encounterId, ct));

        var inventory = api.MapGroup("/inventory").RequireRateLimiting(RateLimitPolicies.Economy);
        inventory.MapGet("/", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetInventoryAsync(user.UserId, ct));
        inventory.MapPost("/{itemId:guid}/equip", (Guid itemId, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.EquipAsync(user.UserId, itemId, ct));
        inventory.MapPost("/{itemId:guid}/unequip", (Guid itemId, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.UnequipAsync(user.UserId, itemId, ct));
        inventory.MapPost("/sell", (SellItemsRequest request, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.SellItemsAsync(user.UserId, request, false, ct));
        inventory.MapPost("/sell-common", (SellItemsRequest request, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.SellItemsAsync(user.UserId, request, true, ct));

        var city = api.MapGroup("/city").RequireRateLimiting(RateLimitPolicies.Economy);
        city.MapGet("/shop", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetShopAsync(user.UserId, ct));
        city.MapPost("/shop/buy", (BuyShopItemRequest request, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.BuyShopItemAsync(user.UserId, request, ct));

        var dungeons = api.MapGroup("/dungeons").RequireRateLimiting(RateLimitPolicies.Combat);
        dungeons.MapGet("/", (IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.GetDungeonsAsync(user.UserId, ct));
        dungeons.MapPost("/{dungeonId}/start", (string dungeonId, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.StartDungeonAsync(user.UserId, dungeonId, ct));
        dungeons.MapPost("/runs/{runId:guid}/continue", (Guid runId, IGameService game, ICurrentUserAccessor user, CancellationToken ct) =>
            game.ContinueDungeonAsync(user.UserId, runId, ct));
    }
}
