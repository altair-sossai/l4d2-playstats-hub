using System.Security.Claims;
using System.Text.Json.Serialization;
using AspNet.Security.OpenId.Steam;
using FluentValidation;
using L4D2PlayStats.Hub.Core.DependencyInjection;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Skins.Services.Contracts;
using L4D2PlayStats.Hub.Web;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Avatars;
using L4D2PlayStats.Hub.Web.Infrastructure.BackgroundServices;
using L4D2PlayStats.Hub.Web.Infrastructure.Backups;
using L4D2PlayStats.Hub.Web.Infrastructure.Backups.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Branding;
using L4D2PlayStats.Hub.Web.Infrastructure.Broadcast;
using L4D2PlayStats.Hub.Web.Infrastructure.Caching;
using L4D2PlayStats.Hub.Web.Infrastructure.Commands;
using L4D2PlayStats.Hub.Web.Infrastructure.Commands.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Errors;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.Health;
using L4D2PlayStats.Hub.Web.Infrastructure.Live;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Infrastructure.Middlewares;
using L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;
using L4D2PlayStats.Hub.Web.Infrastructure.Proxies;
using L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;
using L4D2PlayStats.Hub.Web.Infrastructure.Skins;
using L4D2PlayStats.Hub.Web.Infrastructure.Steam;
using L4D2PlayStats.Hub.Web.Infrastructure.YouTube;
using L4D2PlayStats.Hub.Web.Infrastructure.Telemetry;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

if (HealthCheck.IsCommand(args))
    return await HealthCheck.RunAsync(args);

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", true, true);
builder.WebHost.ConfigureKestrel(options => options.UseSystemd());

builder.Services.AddHubTelemetry(builder.Configuration);
builder.Services.AddHubCore();
builder.Services.AddHubDatabase(builder.Configuration, builder.Environment);

builder.Services.AddLocalization();
builder.Services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();

builder.Services
    .AddControllersWithViews(options => options.Filters.Add<SetupRedirectFilter>())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddResponseCompression(options => options.EnableForHttps = true);
builder.Services.AddPageCache();
builder.Services.AddHubPublicApi(builder.Configuration);
builder.Services.AddHubBroadcastApi();
builder.Services.AddHubOpenApi();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.Scan(scan => scan
    .FromAssemblyOf<Program>()
    .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Service", StringComparison.Ordinal) && !typeof(IHostedService).IsAssignableFrom(type)))
    .AsImplementedInterfaces()
    .WithScopedLifetime());
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddScoped<IAuthorizationHandler, AdministratorHandler>();
builder.Services.AddSingleton<AvatarStore>();
builder.Services.AddSingleton<AvatarQueue>();
builder.Services.AddSingleton<SteamProfileClient>();
builder.Services.AddSingleton<SteamWebApiClient>();
builder.Services.AddSingleton<YouTubeTokenCache>();
builder.Services.AddScoped<YouTubeTokenClient>();
builder.Services.AddSingleton<BrandingStore>();
builder.Services.AddSingleton<ChampionshipImageStore>();
builder.Services.AddSingleton<ICommandCatalog, CommandCatalog>();
builder.Services.AddSingleton<SkinThumbnailStore>();
builder.Services.AddSingleton<ISkinThumbnails>(services => services.GetRequiredService<SkinThumbnailStore>());
builder.Services.AddSingleton<BackupLock>();
builder.Services.AddSingleton<IBackupStorageFactory, AzureBackupStorageFactory>();
builder.Services.AddHostedService<SeasonBackgroundService>();
builder.Services.AddHostedService<BackupBackgroundService>();
builder.Services.AddHostedService<AvatarBackgroundService>();
builder.Services.AddHostedService<SteamDataBackgroundService>();
builder.Services.AddHostedService<PlayerConnectionCleanupBackgroundService>();
builder.Services.AddHostedService<SkinSeasonRefundBackgroundService>();
builder.Services.AddHostedService<SkinAuthorSyncBackgroundService>();
builder.Services.AddHostedService<LivePushBackgroundService>();
builder.Services.AddHostedService<ChampionshipGameBackgroundService>();
builder.Services.AddHostedService<NotificationCleanupBackgroundService>();
builder.Services.AddHostedService<BanReportBackgroundService>();
builder.Services.AddHostedService<ClipBackgroundService>();
builder.Services.AddSingleton<LiveWatchers>();
builder.Services.AddSingleton<LiveNotifier>();
builder.Services.AddHostedService<DraftPushBackgroundService>();
builder.Services.AddSingleton<DraftWatchers>();
builder.Services.AddSingleton<DraftNotifier>();
builder.Services.AddSignalR();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = SteamAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromDays(AppConsts.LoginCookieInDays);
        options.SlidingExpiration = true;
        options.AccessDeniedPath = "/";
    })
    .AddSteam();

builder.Services
    .AddAuthorizationBuilder()
    .AddPolicy(AppConsts.AdministratorPolicy, policy => policy.RequireAuthenticatedUser().AddRequirements(new AdministratorRequirement()));

var trustedProxies = TrustedProxyList.Parse(builder.Configuration[AppConsts.TrustedProxiesSetting]);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    trustedProxies.ApplyTo(options);
});

var app = builder.Build();

if (trustedProxies.Invalid.Count > 0)
    app.Logger.LogWarning("Ignored invalid entries in {Setting}: {Entries}", AppConsts.TrustedProxiesSetting, string.Join(", ", trustedProxies.Invalid));

await app.InitializeHubAsync();

if (HubCommands.IsCommand(args))
    return await app.RunCommandAsync(args);

var cultures = Cultures.Supported();
var localization = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(CoreConsts.DefaultCulture),
    SupportedCultures = cultures,
    SupportedUICultures = cultures
};

localization.RequestCultureProviders.Add(new SiteCultureProvider());

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(new ExceptionHandlerOptions { ExceptionHandlingPath = AppConsts.ErrorPath, SuppressDiagnosticsCallback = _ => true });
    app.UseHsts();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<InGameBrowserMiddleware>();
app.UseMiddleware<LiveHubHeadersMiddleware>();

app.UseWhen(ErrorPages.ShowsPage, branch => branch.UseStatusCodePagesWithReExecute(AppConsts.ErrorStatusPath));
app.UseHubPublicApiProblems();
app.UseMiddleware<ErrorLoggingMiddleware>();
app.UseRequestLocalization(localization);
app.UseResponseCompression();
app.UseStaticFiles(StaticFileCaching.Options());
app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UsePageCache();
app.MapControllers();
app.MapHubOpenApi();
app.MapHub<LiveHub>(AppConsts.LiveHubUrl, options => options.LongPolling.PollTimeout = TimeSpan.FromSeconds(AppConsts.LiveHubLongPollingTimeoutInSeconds));

if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>(AppConsts.DevelopmentSignInSetting))
{
    app.MapGet("/dev/sign-in/{communityId:long}", async (long communityId, string? returnUrl, HttpContext httpContext) =>
    {
        var knownName = await httpContext.RequestServices.GetRequiredService<IPlayerNameService>().KnownNameAsync(communityId, httpContext.RequestAborted);
        var name = string.IsNullOrWhiteSpace(knownName) ? string.Format(AppConsts.DevelopmentSignInNameFormat, communityId) : knownName;
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, communityId.ToString()), new Claim(ClaimTypes.Name, name) };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { IsPersistent = true });

        return Results.Redirect(!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith('/') && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\") ? returnUrl : "/");
    });
}

await app.RunAsync();

return 0;

public partial class Program;
