using ApiHostService = Twenty57.TestApp.Services.ApiHost.Service;

namespace Twenty57.TestApp;

internal sealed class Application(ApiHostService apiHost, ILogger<Application> logger) : IHostedService
{
    private readonly ApiHostService _apiHost = apiHost;
    private readonly ILogger<Application> _logger = logger;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _apiHost.StartAsync(cancellationToken);
        _logger.LogInformation("Application started.");
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Application stopping.");
        await _apiHost.StopAsync(cancellationToken);
    }
}
