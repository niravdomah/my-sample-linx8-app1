using System.Text.Json;
using Reqnroll;
using Twenty57.TestApp.Tests.Fixtures;

namespace Twenty57.TestApp.Tests.StepDefinitions;

[Binding]
public sealed class InfoStepDefinitions(ApiHostFixture fixture, ScenarioState state)
{
    [Given(@"the application is configured with name ""(.*)"", environment ""(.*)"" and worker count (\d+)")]
    public void GivenTheApplicationIsConfiguredWith(string applicationName, string environment, int workerCount)
    {
        fixture.AppSettings.ApplicationName = applicationName;
        fixture.AppSettings.Environment = environment;
        fixture.AppSettings.WorkerCount = workerCount;
    }

    [Then(@"the response body should be JSON with numeric property ""(.*)"" equal to (\d+)")]
    public void ThenTheResponseBodyShouldBeJsonWithNumericPropertyEqualTo(string propertyName, int expectedValue)
    {
        Assert.NotNull(state.LastResponseBody);
        using var doc = JsonDocument.Parse(state.LastResponseBody!);
        Assert.True(doc.RootElement.TryGetProperty(propertyName, out var property), $"Property '{propertyName}' not found.");
        Assert.Equal(expectedValue, property.GetInt32());
    }
}
