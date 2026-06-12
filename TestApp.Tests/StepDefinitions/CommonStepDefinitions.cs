using System.Net.Http;
using Reqnroll;
using Twenty57.TestApp.Tests.Fixtures;

namespace Twenty57.TestApp.Tests.StepDefinitions;

[Binding]
public sealed class CommonStepDefinitions(ApiHostFixture fixture, ScenarioState state)
{
    [When(@"I send a GET request to ""(.*)""")]
    public async Task WhenISendAGetRequestTo(string path)
    {
        state.LastResponse = await fixture.Client.GetAsync(path);
        state.LastResponseBody = await state.LastResponse.Content.ReadAsStringAsync();
    }

    [Then(@"the response status code should be (\d+)")]
    public void ThenTheResponseStatusCodeShouldBe(int statusCode)
    {
        Assert.NotNull(state.LastResponse);
        Assert.Equal(statusCode, (int)state.LastResponse!.StatusCode);
    }
}
