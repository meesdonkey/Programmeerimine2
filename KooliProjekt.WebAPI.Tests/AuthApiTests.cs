using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace KooliProjekt.WebAPI.Tests;

public class AuthApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public AuthApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Protected_request_without_token_is_rejected()
    {
        var response = await _client.GetAsync("/api/Teams");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_does_not_return_a_token()
    {
        var response = await Post("/api/Auth", new { userName = "joao.silva", password = "vale" });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("parool", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Admin_token_has_the_admin_role_and_can_call_protected_endpoints()
    {
        var token = TestAuth.Login(_client, "joao.silva", "Vahe.2020");
        Assert.Contains(ReadClaims(token), claim => claim.Value == "Admin" && IsRole(claim.Type));

        await CanUseTheApi(_client);
    }

    [Fact]
    public async Task Regular_user_has_no_admin_role_and_cannot_use_admin_tools()
    {
        var token = TestAuth.Login(_client, "alexander.ehte", "Vahe.2021");
        Assert.DoesNotContain(ReadClaims(token), claim => claim.Value == "Admin");

        var adminList = await _client.GetAsync("/api/Teams");
        Assert.Equal(HttpStatusCode.Forbidden, adminList.StatusCode);

        var catalog = await _client.GetAsync("/api/Public/tournaments");
        Assert.Equal(HttpStatusCode.OK, catalog.StatusCode);
    }

    [Fact]
    public async Task Save_user_keeps_the_admin_flag()
    {
        var admin = _client;
        TestAuth.Login(admin, "joao.silva", "Vahe.2020");

        var created = await Post("/api/Users", new
        {
            userName = "uus.admin",
            password = "Salasona1",
            isAdmin = true
        });
        var createdBody = await created.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var id = JsonDocument.Parse(createdBody).RootElement.GetProperty("value").GetInt32();

        _client.DefaultRequestHeaders.Authorization = null;
        var token = TestAuth.Login(_client, "uus.admin", "Salasona1");
        Assert.Contains(ReadClaims(token), claim => claim.Value == "Admin" && IsRole(claim.Type));

        var deleted = await _client.DeleteAsync("/api/Users/" + id);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    private static bool IsRole(string type)
    {
        return type == ClaimTypes.Role || type == "role";
    }

    private static IEnumerable<Claim> ReadClaims(string token)
    {
        return new JwtSecurityTokenHandler().ReadJwtToken(token).Claims;
    }

    private async Task CanUseTheApi(HttpClient client)
    {
        var list = await client.GetAsync("/api/Teams");
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);

        var saved = await Post("/api/Teams", new { name = "Auth FC " + Guid.NewGuid().ToString("N") });
        var savedBody = await saved.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var id = JsonDocument.Parse(savedBody).RootElement.GetProperty("value").GetInt32();

        var deleted = await client.DeleteAsync("/api/Teams/" + id);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    private Task<HttpResponseMessage> Post(string url, object body)
    {
        var json = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        return _client.PostAsync(url, json);
    }
}
