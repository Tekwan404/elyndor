using Elyndor.Api;
using Elyndor.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddElyndorInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUserAccessor>();
builder.Services.AddScoped<Elyndor.Application.ICurrentUserAccessor>(sp => sp.GetRequiredService<CurrentUserAccessor>());

builder.Services.AddSingleton(TimeProvider.System);
var telegramToken = builder.Configuration["Telegram:BotToken"];
if (!builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(telegramToken))
    throw new InvalidOperationException("Telegram:BotToken is required outside Development.");
builder.Services.AddAuthentication("Elyndor")
    .AddScheme<TelegramAuthenticationOptions, TelegramAuthenticationHandler>("Elyndor", options =>
    {
        options.BotToken = telegramToken ?? string.Empty;
        options.InitDataLifetime = TimeSpan.FromMinutes(
            builder.Configuration.GetValue("Telegram:InitDataLifetimeMinutes", 10));
    });
builder.Services.AddAuthorization();
builder.Services.AddElyndorRateLimiting(builder.Configuration);

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
{
    if (builder.Environment.IsDevelopment()) policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    else policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
}));

var app = builder.Build();
app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok", game = "Elyndor" }));
app.MapElyndorEndpoints();
if (app.Environment.IsDevelopment()) app.MapDevelopmentAdminEndpoints();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<GameDbContext>();
    await db.Database.MigrateAsync();
    await DevelopmentData.EnsureAsync(db);
}

app.Run();

public partial class Program;
