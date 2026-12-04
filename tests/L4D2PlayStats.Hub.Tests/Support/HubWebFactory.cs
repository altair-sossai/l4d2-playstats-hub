using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support.Backups;
using L4D2PlayStats.Hub.Web.Infrastructure.Backups.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace L4D2PlayStats.Hub.Tests.Support;

public partial class HubWebFactory : WebApplicationFactory<Program>
{
    public const long Administrator = 76561198000000100;
    public const long Player = 76561198000000200;
    public const string UserHeader = "X-Test-User";
    public const string TokenField = "__RequestVerificationToken";
    public const string NamelessHeader = "X-Test-Nameless";

    private readonly TestDatabase _database = new();
    private readonly string _root = Path.Combine(Path.GetTempPath(), "l4d2-playstats-hub-tests", Guid.NewGuid().ToString("N"));

    public FakeBackupStorageFactory Backups { get; } = new();

    public string DataDirectory => Path.Combine(_root, "data");

    public string SecretsKeyFile => Path.Combine(_root, "secrets.key");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Hub:DataDirectory", DataDirectory);
        builder.UseSetting("Hub:SecretsKeyFile", SecretsKeyFile);

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IHostedService>();
            services.RemoveAll<DbContextOptions<HubDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<HubDbContext>>();
            services.AddDbContext<HubDbContext>(_database.Configure);
            services.RemoveAll<IBackupStorageFactory>();
            services.AddSingleton<IBackupStorageFactory>(Backups);

            services
                .AddAuthentication(TestAuthenticationHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(TestAuthenticationHandler.SchemeName, _ => { });

            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultScheme = TestAuthenticationHandler.SchemeName;
                options.DefaultAuthenticateScheme = TestAuthenticationHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthenticationHandler.SchemeName;
                options.DefaultForbidScheme = TestAuthenticationHandler.SchemeName;
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
            return;

        _database.Dispose();

        if (Directory.Exists(_root))
            Directory.Delete(_root, true);
    }

    public HttpClient Client(long? user = null)
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        if (user != null)
            client.DefaultRequestHeaders.Add(UserHeader, user.Value.ToString());

        return client;
    }

    public async Task<T> RunAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        using var scope = Services.CreateScope();

        return await action(scope.ServiceProvider);
    }

    public async Task RunAsync(Func<IServiceProvider, Task> action)
    {
        using var scope = Services.CreateScope();

        await action(scope.ServiceProvider);
    }

    public async Task CompleteSetupAsync()
    {
        await RunAsync(async services =>
        {
            await services.GetRequiredService<IAdministratorService>().AddAsync(Administrator, "Admin");
            await services.GetRequiredService<ISetupService>().CompleteAsync();
        });
    }

    public Task<GameServerCredentials> CreateServerAsync(string name = "Test Server")
    {
        return RunAsync(services => services.GetRequiredService<IGameServerService>().CreateAsync(name, null));
    }

    public Task SaveAsync<T>(T settings) where T : class, new()
    {
        return RunAsync(services => services.GetRequiredService<ISettingsService>().SaveAsync(settings));
    }

    public HttpClient ServerClient(GameServerCredentials credentials)
    {
        var client = Client();

        client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", credentials.Token);

        return client;
    }

    public static Task<HttpResponseMessage> UploadAsync(HttpClient serverClient, StatisticsBuilder builder)
    {
        return serverClient.PostAsJsonAsync("/api/statistics", new { fileName = builder.FileName, content = builder.Content });
    }

    public static string Token(string html)
    {
        return TokenPattern().Match(html).Groups[1].Value;
    }

    public static async Task<string> TokenAsync(HttpClient client, string page)
    {
        return Token(await client.GetStringAsync(page));
    }

    public static async Task<HttpResponseMessage> PostFormAsync(HttpClient client, string formPage, string action, IEnumerable<KeyValuePair<string, string>> fields)
    {
        var form = fields.Where(field => field.Key != TokenField).Append(new KeyValuePair<string, string>(TokenField, await TokenAsync(client, formPage)));

        return await client.PostAsync(action, new FormUrlEncodedContent(form));
    }

    public static async Task<HttpResponseMessage> PostMultipartAsync(HttpClient client, string formPage, string action, IEnumerable<(string Name, string Value)> fields, params (string Field, string FileName, byte[] Content)[] files)
    {
        using var content = new MultipartFormDataContent { { new StringContent(await TokenAsync(client, formPage)), TokenField } };

        foreach (var (name, value) in fields)
            content.Add(new StringContent(value), name);

        foreach (var (field, fileName, bytes) in files)
        {
            var part = new ByteArrayContent(bytes);

            part.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            content.Add(part, field, fileName);
        }

        return await client.PostAsync(action, content);
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenPattern();
}
