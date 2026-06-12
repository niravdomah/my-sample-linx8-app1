using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Twenty57.Linx.Interfaces.Solution;

namespace Twenty57.TestApp.Services.ApiHost;

public sealed class Service(AppSettings appSettings, ILogger<Service> logger) : IService
{
    public const string SpecResourceName = "Twenty57.TestApp.Services.ApiHost.ApiHost.yaml";
    public const string SpecRoute = "/swagger/ApiHost.yaml";

    private readonly AppSettings _appSettings = appSettings;
    private readonly ILogger<Service> _logger = logger;
    private WebApplication? _app;

    public bool IsStarted => _app is not null;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var uri = new Uri(_appSettings.ApiHost.Uri);
        var baseUrl = $"{uri.Scheme}://{uri.Authority}";
        var pathBase = uri.AbsolutePath.TrimEnd('/');

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls(baseUrl);
        builder.Services.AddSingleton(_appSettings);
        ConfigureServices(builder);

        _app = builder.Build();
        ConfigurePipeline(_app, pathBase);

        await _app.StartAsync(cancellationToken);
        _logger.LogInformation("ApiHost started at {Uri}.", _appSettings.ApiHost.Uri);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_app is null)
            return;

        await _app.StopAsync(cancellationToken);
        await _app.DisposeAsync();
        _app = null;
        _logger.LogInformation("ApiHost stopped.");
    }

    public static void ConfigureServices(WebApplicationBuilder builder)
    {
        builder.Services.AddControllers().AddApplicationPart(typeof(Controller).Assembly);
    }

    public static void ConfigurePipeline(WebApplication app, string? pathBase = null)
    {
        if (!string.IsNullOrEmpty(pathBase))
            app.UsePathBase(pathBase);

        if (app.Environment.IsDevelopment())
        {
            app.MapGet(SpecRoute, () =>
            {
                using var stream = typeof(Service).Assembly.GetManifestResourceStream(SpecResourceName)
                    ?? throw new InvalidOperationException($"Embedded resource '{SpecResourceName}' not found.");
                using var reader = new StreamReader(stream);
                return Results.Text(reader.ReadToEnd(), "application/yaml");
            }).AllowAnonymous();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint(SpecRoute, "ApiHost");
                options.RoutePrefix = "swagger";
            });
        }

        app.MapControllers();
    }
}
