using System.Net;
using System.Text.Json;

namespace KooliProjekt.WebAPI.Tests;

public class ListFilterTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public ListFilterTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
        TestAuth.Login(_client, "joao.silva", "Vahe.2020");
    }

    [Fact]
    public async Task User_name_and_prediction_flag_narrow_the_list()
    {
        var found = await Rows("/api/Users?UserName=joao&HasPredictions=true");
        Assert.Contains(found, row => row.GetProperty("userName").GetString() == "joao.silva");

        var missing = await Rows("/api/Users?UserName=poleolemaski");
        Assert.Empty(missing);
    }

    [Fact]
    public async Task Team_name_and_tournament_narrow_the_list()
    {
        var found = await Rows("/api/Teams?Name=Arsenal&TournamentId=1");
        Assert.Contains(found, row => row.GetProperty("name").GetString() == "Arsenal");

        var missing = await Rows("/api/Teams?Name=Arsenal&TournamentId=999999");
        Assert.Empty(missing);
    }

    [Fact]
    public async Task Tournament_empty_and_minimum_matches_cannot_both_be_true()
    {
        var body = await Get("/api/Tournaments?IsEmpty=true&MinMatchCount=1");
        AssertEmptyPage(body);

        var withMatches = await Rows("/api/Tournaments?Name=Premier&IsEmpty=false&MinMatchCount=1");
        Assert.Contains(withMatches, row => row.GetProperty("name").GetString()!.Contains("Premier"));
        Assert.All(withMatches, row => Assert.True(row.GetProperty("matchCount").GetInt32() >= 1));
    }

    [Fact]
    public async Task Match_impossible_filters_return_an_empty_page()
    {
        AssertEmptyPage(await Get("/api/Matches?DateFrom=2026-06-01&DateTo=2024-01-01"));
        AssertEmptyPage(await Get("/api/Matches?IsGoalless=true&IsDraw=false"));
        AssertEmptyPage(await Get("/api/Matches?Team1Id=1&Team2Id=1"));

        var draws = await Rows("/api/Matches?IsDraw=true&TournamentId=1");
        Assert.NotEmpty(draws);
        Assert.All(draws, row =>
            Assert.Equal(row.GetProperty("team1Score").GetInt32(), row.GetProperty("team2Score").GetInt32()));
    }

    [Fact]
    public async Task Prediction_exact_and_miss_cannot_both_be_true()
    {
        AssertEmptyPage(await Get("/api/Predictions?IsExact=true&IsMiss=true"));
        AssertEmptyPage(await Get("/api/Predictions?MinPoints=5&MaxPoints=2"));
        AssertEmptyPage(await Get("/api/Predictions?IsExact=true&MaxPoints=4"));
        AssertEmptyPage(await Get("/api/Predictions?IsMiss=true&MinPoints=1"));

        var exact = await Rows("/api/Predictions?UserId=1&IsExact=true&MinPoints=5&MaxPoints=5");
        Assert.NotEmpty(exact);
        Assert.All(exact, row =>
        {
            Assert.Equal(1, row.GetProperty("userId").GetInt32());
            Assert.Equal(5, row.GetProperty("points").GetInt32());
        });
    }

    [Fact]
    public async Task Scoreboard_empty_and_minimum_score_cannot_both_be_true()
    {
        AssertEmptyPage(await Get("/api/Scoreboards?IsEmpty=true&MinScore=1"));
        AssertEmptyPage(await Get("/api/Scoreboards?MinScore=20&MaxScore=1"));

        var sample = (await Rows("/api/Scoreboards"))[0];
        var tournamentId = sample.GetProperty("tournamentId").GetInt32();
        var userId = sample.GetProperty("userId").GetInt32();
        var score = sample.GetProperty("score").GetInt32();
        var emptyFlag = score == 0 ? "true" : "false";
        var rows = await Rows("/api/Scoreboards?TournamentId=" + tournamentId
            + "&UserId=" + userId
            + "&IsEmpty=" + emptyFlag
            + "&MinScore=" + score
            + "&MaxScore=" + score);
        Assert.NotEmpty(rows);
        Assert.All(rows, row =>
        {
            Assert.Equal(tournamentId, row.GetProperty("tournamentId").GetInt32());
            Assert.Equal(userId, row.GetProperty("userId").GetInt32());
            Assert.Equal(score, row.GetProperty("score").GetInt32());
        });
    }

    private async Task<string> Get(string url)
    {
        var response = await _client.GetAsync(url);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return body;
    }

    private async Task<List<JsonElement>> Rows(string url)
    {
        using var document = JsonDocument.Parse(await Get(url));
        return document.RootElement.GetProperty("value").GetProperty("results").EnumerateArray().Select(item => item.Clone()).ToList();
    }

    private static void AssertEmptyPage(string body)
    {
        using var document = JsonDocument.Parse(body);
        var page = document.RootElement.GetProperty("value");
        Assert.Equal(0, page.GetProperty("rowCount").GetInt32());
        Assert.Equal(0, page.GetProperty("results").GetArrayLength());
    }
}
