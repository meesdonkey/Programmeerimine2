using System.Net;
using System.Text.Json;

namespace KooliProjekt.WebAPI.Tests;

public class FeatureApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public FeatureApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
        TestAuth.Login(_client, "joao.silva", "Vahe.2020");
    }

    [Theory]
    [InlineData("Users", "joao.silva")]
    [InlineData("Teams", "Arsenal")]
    [InlineData("Tournaments", "Premier League 2024/25")]
    [InlineData("Matches", "team1Score")]
    [InlineData("Predictions", "points")]
    [InlineData("Scoreboards", "score")]
    public async Task List_returns_existing_rows(string controller, string expectedText)
    {
        var response = await _client.GetAsync("/api/" + controller);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(body);
        var results = document.RootElement.GetProperty("value").GetProperty("results");
        Assert.Equal(JsonValueKind.Array, results.ValueKind);
        Assert.True(results.GetArrayLength() > 0);
        Assert.Contains(expectedText, body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Users", "userName", "joao.silva")]
    [InlineData("Teams", "name", "Arsenal")]
    [InlineData("Tournaments", "name", "Premier League 2024/25")]
    public async Task Get_existing_returns_the_row(string controller, string propertyName, string expected)
    {
        var response = await _client.GetAsync("/api/" + controller + "/1");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(body);
        var value = document.RootElement.GetProperty("value");
        Assert.Equal(1, value.GetProperty("id").GetInt32());
        Assert.Equal(expected, value.GetProperty(propertyName).GetString());
    }

    [Theory]
    [InlineData("Matches")]
    [InlineData("Predictions")]
    [InlineData("Scoreboards")]
    public async Task Get_existing_returns_ok(string controller)
    {
        var response = await _client.GetAsync("/api/" + controller + "/1");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(body);
        Assert.Equal(1, document.RootElement.GetProperty("value").GetProperty("id").GetInt32());
    }

    [Theory]
    [InlineData("Users")]
    [InlineData("Teams")]
    [InlineData("Tournaments")]
    [InlineData("Matches")]
    [InlineData("Predictions")]
    [InlineData("Scoreboards")]
    public async Task Get_missing_returns_not_found(string controller)
    {
        var response = await _client.GetAsync("/api/" + controller + "/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("Users", "0")]
    [InlineData("Users", "-1")]
    [InlineData("Teams", "0")]
    [InlineData("Teams", "-3")]
    [InlineData("Tournaments", "0")]
    [InlineData("Matches", "0")]
    [InlineData("Predictions", "0")]
    [InlineData("Scoreboards", "0")]
    public async Task Get_invalid_id_returns_not_found(string controller, string id)
    {
        var response = await _client.GetAsync("/api/" + controller + "/" + id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        Assert.True(document.RootElement.GetProperty("propertyErrors").TryGetProperty("id", out _));
    }

    [Fact]
    public async Task Get_user_does_not_return_password()
    {
        var response = await _client.GetAsync("/api/Users/1");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain("password", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Vahe.", body, StringComparison.Ordinal);
    }
}
