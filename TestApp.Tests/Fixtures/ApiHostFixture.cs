using System.Net.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Twenty57.TestApp.Services.ApiHost;

namespace Twenty57.TestApp.Tests.Fixtures;

public sealed class ApiHostFixture : IDisposable
{
    private readonly WebApplication _app;

    public ApiHostFixture()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(AppSettings);
        Service.ConfigureServices(builder);

        _app = builder.Build();
        Service.ConfigurePipeline(_app);
        _app.StartAsync().GetAwaiter().GetResult();

        Client = _app.GetTestClient();
    }

    public AppSettings AppSettings { get; } = new();

    public HttpClient Client { get; }

    public void Dispose()
    {
        Client.Dispose();
        _app.StopAsync().GetAwaiter().GetResult();
        ((IDisposable)_app).Dispose();
    }
}
