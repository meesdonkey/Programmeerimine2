using System.Net;
using System.Text;
using System.Text.Json;

namespace KooliProjekt.WebAPI.Tests;

public class PublicApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public PublicApiTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Guest_can_register_but_cannot_browse_without_logging_in()
    {
        var guest = _factory.CreateClient();
        var hidden = await guest.GetAsync("/api/Public/tournaments");
        Assert.Equal(HttpStatusCode.Unauthorized, hidden.StatusCode);

        var registered = await Post(guest, "/api/Public/register", new { userName = "kylaline.uks", password = "Kylaline1" });
        Assert.Equal(HttpStatusCode.OK, registered.StatusCode);

        var taken = await Post(guest, "/api/Public/register", new { userName = "kylaline.uks", password = "Kylaline1" });
        Assert.Equal(HttpStatusCode.BadRequest, taken.StatusCode);
    }

    [Fact]
    public async Task Two_players_play_through_the_public_api_without_seeing_each_other()
    {
        var playerA = _factory.CreateClient();
        var playerB = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await Post(playerA, "/api/Public/register", new { userName = "mangija.a", password = "Mangija1" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Post(playerB, "/api/Public/register", new { userName = "mangija.b", password = "Mangija1" })).StatusCode);
        TestAuth.Login(playerA, "mangija.a", "Mangija1");
        TestAuth.Login(playerB, "mangija.b", "Mangija1");

        Assert.Equal("mangija.a", (await GetValue(playerA, "/api/Public/profile")).GetProperty("userName").GetString());
        Assert.Equal("mangija.b", (await GetValue(playerB, "/api/Public/profile")).GetProperty("userName").GetString());

        var tournaments = await GetValue(playerA, "/api/Public/tournaments");
        Assert.True(tournaments.GetProperty("results").GetArrayLength() > 0);
        var matches = await GetValue(playerA, "/api/Public/matches");
        var match = matches.GetProperty("results")[0];
        var tournamentId = match.GetProperty("tournamentId").GetInt32();
        var matchId = match.GetProperty("id").GetInt32();
        var actual1 = match.GetProperty("team1Score").GetInt32();
        var actual2 = match.GetProperty("team2Score").GetInt32();
        Assert.True((await GetValue(playerB, "/api/Public/teams")).GetProperty("results").GetArrayLength() > 0);

        var submitted = await Post(playerA, "/api/Public/predictions", new { matchId, team1Score = actual1, team2Score = actual2 });
        var submittedText = await submitted.Content.ReadAsStringAsync();
        Assert.True(submitted.StatusCode == HttpStatusCode.OK, submittedText);
        var predictionId = JsonDocument.Parse(submittedText).RootElement.GetProperty("value").GetInt32();

        var duplicate = await Post(playerA, "/api/Public/predictions", new { matchId, team1Score = 0, team2Score = 0 });
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);

        Assert.Contains(predictionId, Ids(await GetValue(playerA, "/api/Public/my-predictions")));
        Assert.DoesNotContain(predictionId, Ids(await GetValue(playerB, "/api/Public/my-predictions")));

        var stolen = await Post(playerB, "/api/Public/predictions/change", new { predictionId, team1Score = 8, team2Score = 8 });
        Assert.Equal(HttpStatusCode.BadRequest, stolen.StatusCode);
        var unchanged = Find(await GetValue(playerA, "/api/Public/my-predictions"), predictionId);
        Assert.Equal(actual1, unchanged.GetProperty("predictedTeam1Score").GetInt32());

        var otherScore = actual2 == 0 ? 1 : actual2 - 1;
        var changed = await Post(playerA, "/api/Public/predictions/change", new { predictionId, team1Score = actual1, team2Score = otherScore });
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var updated = Find(await GetValue(playerA, "/api/Public/my-predictions"), predictionId);
        Assert.Equal(otherScore, updated.GetProperty("predictedTeam2Score").GetInt32());

        var removedByOther = await playerB.DeleteAsync("/api/Public/predictions/" + predictionId);
        Assert.Equal(HttpStatusCode.BadRequest, removedByOther.StatusCode);
        Assert.Contains(predictionId, Ids(await GetValue(playerA, "/api/Public/my-predictions")));

        var myResults = await GetValue(playerA, "/api/Public/my-results");
        Assert.Contains(tournamentId, myResults.GetProperty("results").EnumerateArray().Select(item => item.GetProperty("tournamentId").GetInt32()));
        foreach (var item in (await GetValue(playerB, "/api/Public/my-results")).GetProperty("results").EnumerateArray())
        {
            Assert.Equal("mangija.b", item.GetProperty("userName").GetString());
        }

        var board = await GetValue(playerB, "/api/Public/leaderboard?TournamentId=" + tournamentId);
        Assert.Contains("mangija.a", board.ToString(), StringComparison.Ordinal);

        Assert.Equal(HttpStatusCode.OK, (await Post(playerA, "/api/Public/profile", new { userName = "mangija.a2", password = "UusParool1" })).StatusCode);
        Assert.Equal("mangija.a2", (await GetValue(playerA, "/api/Public/profile")).GetProperty("userName").GetString());
        Assert.Equal("mangija.b", (await GetValue(playerB, "/api/Public/profile")).GetProperty("userName").GetString());
        TestAuth.Login(playerA, "mangija.a2", "UusParool1");

        var photos = await playerA.GetAsync("/api/Public/teams/1/photos");
        Assert.Equal(HttpStatusCode.OK, photos.StatusCode);

        var negative = await Post(playerA, "/api/Public/predictions", new { matchId = matchId + 1, team1Score = -1, team2Score = 0 });
        Assert.Equal(HttpStatusCode.BadRequest, negative.StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await playerA.DeleteAsync("/api/Public/predictions/" + predictionId)).StatusCode);
        Assert.DoesNotContain(predictionId, Ids(await GetValue(playerA, "/api/Public/my-predictions")));
    }

    private static async Task<HttpResponseMessage> Post(HttpClient client, string url, object body)
    {
        var json = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        return await client.PostAsync(url, json);
    }

    private static async Task<JsonElement> GetValue(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, body);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.GetProperty("value").Clone();
    }

    private static List<int> Ids(JsonElement page)
    {
        return page.GetProperty("results").EnumerateArray().Select(item => item.GetProperty("id").GetInt32()).ToList();
    }

    private static JsonElement Find(JsonElement page, int id)
    {
        return page.GetProperty("results").EnumerateArray().First(item => item.GetProperty("id").GetInt32() == id);
    }
}
