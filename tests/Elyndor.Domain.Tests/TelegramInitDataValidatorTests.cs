using System.Security.Cryptography;
using System.Text;
using Elyndor.Api;
using Microsoft.AspNetCore.WebUtilities;

namespace Elyndor.Domain.Tests;

public sealed class TelegramInitDataValidatorTests
{
    private const string BotToken = "123456789:test-token-known-only-to-tests";
    private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

    [Fact]
    public void Validate_AcceptsAuthenticRecentInitData()
    {
        var initData = CreateInitData(Now.AddMinutes(-2));

        var result = TelegramInitDataValidator.Validate(initData, BotToken, Now, TimeSpan.FromMinutes(10));

        Assert.True(result.IsValid);
        Assert.Equal(987654321, result.User?.Id);
        Assert.Equal("ElyndorHero", result.User?.Username);
    }

    [Fact]
    public void Validate_RejectsTamperedUserData()
    {
        var initData = CreateInitData(Now).Replace("ElyndorHero", "Attacker", StringComparison.Ordinal);

        var result = TelegramInitDataValidator.Validate(initData, BotToken, Now, TimeSpan.FromMinutes(10));

        Assert.False(result.IsValid);
        Assert.Contains("Подпись", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_RejectsExpiredInitData()
    {
        var initData = CreateInitData(Now.AddMinutes(-11));

        var result = TelegramInitDataValidator.Validate(initData, BotToken, Now, TimeSpan.FromMinutes(10));

        Assert.False(result.IsValid);
        Assert.Contains("истёк", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_RejectsDuplicateFields()
    {
        var initData = $"{CreateInitData(Now)}&auth_date=1800000000";

        var result = TelegramInitDataValidator.Validate(initData, BotToken, Now, TimeSpan.FromMinutes(10));

        Assert.False(result.IsValid);
        Assert.Contains("повторяющиеся", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    private static string CreateInitData(DateTimeOffset authDate)
    {
        var fields = new Dictionary<string, string?>
        {
            ["auth_date"] = authDate.ToUnixTimeSeconds().ToString(),
            ["query_id"] = "AAHdF6IQAAAAAN0XohDhrOrc",
            ["user"] = "{\"id\":987654321,\"first_name\":\"Elyndor\",\"last_name\":\"Hero\",\"username\":\"ElyndorHero\"}"
        };
        var dataCheckString = string.Join('\n', fields.OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => $"{x.Key}={x.Value}"));
        var secretKey = HMACSHA256.HashData(Encoding.UTF8.GetBytes("WebAppData"), Encoding.UTF8.GetBytes(BotToken));
        fields["hash"] = Convert.ToHexString(HMACSHA256.HashData(secretKey, Encoding.UTF8.GetBytes(dataCheckString))).ToLowerInvariant();
        return QueryHelpers.AddQueryString(string.Empty, fields).TrimStart('?');
    }
}
