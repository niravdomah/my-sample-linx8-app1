using Twenty57.Linx.Interfaces.Solution;

namespace Twenty57.TestApp;

[AppSettings]
public sealed class AppSettings
{
    public ApiHostSettings ApiHost { get; set; } = new();
    public string? ApplicationName { get; set; }
    public string? Environment { get; set; }
    public int WorkerCount { get; set; }
}

public sealed class ApiHostSettings
{
    public string Uri { get; set; } = "http://localhost:5001";
}
