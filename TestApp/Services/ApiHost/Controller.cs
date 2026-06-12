using Microsoft.AspNetCore.Mvc;

namespace Twenty57.TestApp.Services.ApiHost;

public sealed class Controller(AppSettings appSettings) : ControllerBase
{
    private readonly AppSettings _appSettings = appSettings;

    public override Task<ActionResult<HealthStatus>> GetHealth(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<ActionResult<HealthStatus>>(Ok(new HealthStatus { Status = "Healthy" }));
    }

    public override Task<ActionResult<ServiceInfo>> GetInfo(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<ActionResult<ServiceInfo>>(Ok(new ServiceInfo
        {
            ApplicationName = _appSettings.ApplicationName,
            Environment = _appSettings.Environment,
            WorkerCount = _appSettings.WorkerCount,
        }));
    }
}
