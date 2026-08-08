using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Elyndor.Application;
using Elyndor.Domain;
using Elyndor.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace Elyndor.Api;

public static class DevelopmentIdentity
{
    public static readonly Guid UserId = Guid.Parse("10000000-0000-0000-0000-000000000001");
}

public sealed class TelegramAuthenticationOptions : AuthenticationSchemeOptions
{
    public string BotToken { get; set; } = string.Empty;
    public TimeSpan InitDataLifetime { get; set; } = TimeSpan.FromMinutes(10);
}

public sealed class TelegramAuthenticationHandler(
    IOptionsMonitor<TelegramAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IWebHostEnvironment environment,
    GameDbContext db,
    TimeProvider timeProvider)
    : AuthenticationHandler<TelegramAuthenticationOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authorization = Request.Headers.Authorization.ToString();
        if (!authorization.StartsWith("tma ", StringComparison.OrdinalIgnoreCase))
            return environment.IsDevelopment() ? DevelopmentResult() : AuthenticateResult.NoResult();

        var initData = authorization[4..];
        if (string.IsNullOrWhiteSpace(Options.BotToken))
            return AuthenticateResult.Fail("Токен Telegram-бота не настроен.");

        var validation = TelegramInitDataValidator.Validate(
            initData, Options.BotToken, timeProvider.GetUtcNow(), Options.InitDataLifetime);
        if (!validation.IsValid || validation.User is null)
            return AuthenticateResult.Fail(validation.Error ?? "Данные запуска Telegram недействительны.");

        var user = await FindOrCreateUserAsync(validation.User, Context.RequestAborted);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim("telegram_user_id", validation.User.Id.ToString())
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }

    private async Task<GameUser> FindOrCreateUserAsync(TelegramUserData telegramUser, CancellationToken cancellationToken)
    {
        var existing = await db.Users.SingleOrDefaultAsync(x => x.TelegramUserId == telegramUser.Id, cancellationToken);
        if (existing is not null) return existing;

        var displayName = BuildDisplayName(telegramUser);
        var user = new GameUser
        {
            Id = Guid.NewGuid(), TelegramUserId = telegramUser.Id, DisplayName = displayName,
            Character = new Character
            {
                Id = Guid.NewGuid(), Name = displayName[..Math.Min(displayName.Length, 32)],
                Class = CharacterClass.Warrior, LocationId = GameDataIds.Everfall,
                CurrentHealth = 50,
                Stats = new CharacterStats { Strength = 8, Dexterity = 4, Intelligence = 2, Vitality = 6 }
            }
        };
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return user;
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            var concurrentlyCreated = await db.Users.SingleOrDefaultAsync(
                x => x.TelegramUserId == telegramUser.Id, cancellationToken);
            if (concurrentlyCreated is null) throw;
            return concurrentlyCreated;
        }
    }

    private AuthenticateResult DevelopmentResult()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, DevelopmentIdentity.UserId.ToString()),
            new Claim(ClaimTypes.Name, "Arin")
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }

    private static string BuildDisplayName(TelegramUserData user)
    {
        var fullName = string.Join(' ', new[] { user.FirstName, user.LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var value = string.IsNullOrWhiteSpace(fullName) ? user.Username ?? $"Player{user.Id}" : fullName;
        return value.Trim()[..Math.Min(value.Trim().Length, 64)];
    }
}

public static class TelegramInitDataValidator
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static TelegramInitDataValidationResult Validate(
        string initData, string botToken, DateTimeOffset now, TimeSpan lifetime)
    {
        if (string.IsNullOrWhiteSpace(initData) || string.IsNullOrWhiteSpace(botToken))
            return Invalid("Отсутствуют данные запуска Telegram или токен бота.");

        var parsed = QueryHelpers.ParseQuery(initData);
        if (parsed.Any(x => x.Value.Count != 1))
            return Invalid("Данные запуска Telegram содержат повторяющиеся поля.");
        if (!TryGetSingle(parsed, "hash", out var receivedHash) || receivedHash.Length != 64)
            return Invalid("Хеш данных запуска Telegram отсутствует или имеет неверный формат.");
        if (!TryGetSingle(parsed, "auth_date", out var authDateText) ||
            !long.TryParse(authDateText, out var authDateUnix))
            return Invalid("Дата авторизации Telegram отсутствует или имеет неверный формат.");
        if (!TryGetSingle(parsed, "user", out var userJson))
            return Invalid("Данные пользователя Telegram отсутствуют.");
        var dataCheckString = string.Join('\n', parsed
            .Where(x => !string.Equals(x.Key, "hash", StringComparison.Ordinal))
            .OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => $"{x.Key}={x.Value[0]}"));
        var secretKey = HMACSHA256.HashData(Encoding.UTF8.GetBytes("WebAppData"), Encoding.UTF8.GetBytes(botToken));
        var expectedHash = HMACSHA256.HashData(secretKey, Encoding.UTF8.GetBytes(dataCheckString));
        byte[] receivedHashBytes;
        try { receivedHashBytes = Convert.FromHexString(receivedHash); }
        catch (FormatException) { return Invalid("Хеш данных запуска Telegram имеет неверный формат."); }
        if (!CryptographicOperations.FixedTimeEquals(expectedHash, receivedHashBytes))
            return Invalid("Подпись данных запуска Telegram недействительна.");

        DateTimeOffset authDate;
        try { authDate = DateTimeOffset.FromUnixTimeSeconds(authDateUnix); }
        catch (ArgumentOutOfRangeException) { return Invalid("Дата авторизации Telegram находится вне допустимого диапазона."); }
        if (authDate > now.AddMinutes(1) || now - authDate > lifetime)
            return Invalid("Срок действия данных запуска Telegram истёк.");

        TelegramUserData? user;
        try { user = JsonSerializer.Deserialize<TelegramUserData>(userJson, JsonOptions); }
        catch (JsonException) { return Invalid("Данные пользователя Telegram имеют неверный формат."); }
        if (user is null || user.Id <= 0)
            return Invalid("Идентификатор пользователя Telegram недействителен.");
        return new TelegramInitDataValidationResult(true, user, null);
    }

    private static bool TryGetSingle(Dictionary<string, StringValues> values, string key, out string value)
    {
        if (values.TryGetValue(key, out var entries) && entries.Count == 1 && !string.IsNullOrEmpty(entries[0]))
        {
            value = entries[0]!;
            return true;
        }
        value = string.Empty;
        return false;
    }

    private static TelegramInitDataValidationResult Invalid(string error) => new(false, null, error);
}

public sealed record TelegramInitDataValidationResult(bool IsValid, TelegramUserData? User, string? Error);

public sealed record TelegramUserData(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("first_name")] string? FirstName,
    [property: JsonPropertyName("last_name")] string? LastName,
    [property: JsonPropertyName("username")] string? Username);

public sealed class CurrentUserAccessor(IHttpContextAccessor context) : ICurrentUserAccessor
{
    public Guid UserId => Guid.TryParse(context.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
        ? id : throw new UnauthorizedAccessException("Authenticated user id is missing.");
}
