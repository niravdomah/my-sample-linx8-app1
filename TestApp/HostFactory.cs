using Twenty57.Linx.Interfaces.Solution;
using ApiHostService = Twenty57.TestApp.Services.ApiHost.Service;

namespace Twenty57.TestApp;

public sealed class HostFactory : IHostFactory
{
    public IHost Create()
    {
        var builder = Host.CreateApplicationBuilder();

        var appSettings = builder.Configuration.Get<AppSettings>()!;
        builder.Services.AddSingleton(appSettings);

        builder.Services.AddSingleton<ApiHostService>();

        builder.Services.AddHostedService<Application>();

        return builder.Build();
    }
}
