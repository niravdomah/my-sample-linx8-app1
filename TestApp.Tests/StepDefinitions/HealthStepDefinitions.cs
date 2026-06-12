using System.Text.Json;
using Reqnroll;

namespace Twenty57.TestApp.Tests.StepDefinitions;

[Binding]
public sealed class HealthStepDefinitions(ScenarioState state)
{
    [Then(@"the response body should be JSON with property ""(.*)"" equal to ""(.*)""")]
    public void ThenTheResponseBodyShouldBeJsonWithPropertyEqualTo(string propertyName, string expectedValue)
    {
        Assert.NotNull(state.LastResponseBody);
        using var doc = JsonDocument.Parse(state.LastResponseBody!);
        Assert.True(doc.RootElement.TryGetProperty(propertyName, out var property), $"Property '{propertyName}' not found.");
        Assert.Equal(expectedValue, property.GetString());
    }
}
