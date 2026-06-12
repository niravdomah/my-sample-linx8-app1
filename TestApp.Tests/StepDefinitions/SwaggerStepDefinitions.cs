using Reqnroll;
using Twenty57.TestApp.Services.ApiHost;
using Twenty57.TestApp.Tests.Fixtures;

namespace Twenty57.TestApp.Tests.StepDefinitions;

[Binding]
public sealed class SwaggerStepDefinitions(ApiHostFixture fixture, ScenarioState state)
{
    [When(@"I send a GET request to the configured OpenAPI spec route")]
    public async Task WhenISendAGetRequestToTheConfiguredOpenApiSpecRoute()
    {
        state.LastResponse = await fixture.Client.GetAsync(Service.SpecRoute);
        state.LastResponseBody = await state.LastResponse.Content.ReadAsStringAsync();
    }

    [Then(@"the response body should contain ""(.*)""")]
    public void ThenTheResponseBodyShouldContain(string expected)
    {
        Assert.NotNull(state.LastResponseBody);
        Assert.Contains(expected, state.LastResponseBody!);
    }
}
