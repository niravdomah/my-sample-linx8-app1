using System.Net.Http;

namespace Twenty57.TestApp.Tests.StepDefinitions;

public sealed class ScenarioState
{
    public HttpResponseMessage? LastResponse { get; set; }
    public string? LastResponseBody { get; set; }
}
