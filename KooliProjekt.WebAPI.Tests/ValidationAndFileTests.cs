using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using KooliProjekt.Application.Features.Teams;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace KooliProjekt.WebAPI.Tests;

public class ValidationAndFileTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public ValidationAndFileTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuth.Login(_client, "joao.silva", "Vahe.2020");
    }

    [Theory]
    [InlineData("Users")]
    [InlineData("Teams")]
    [InlineData("Tournaments")]
    [InlineData("Matches")]
    [InlineData("Predictions")]
    [InlineData("Scoreboards")]
    public async Task List_rejects_page_and_page_size(string controller)
    {
        await ExpectError("/api/" + controller + "?Page=0", "page", "greater than");
        await ExpectError("/api/" + controller + "?PageSize=0", "pageSize", "between 1 and 100");
        await ExpectError("/api/" + controller + "?PageSize=101", "pageSize", "between 1 and 100");

        var ok = await _client.GetAsync("/api/" + controller + "?Page=1&PageSize=10");
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
    }

    [Fact]
    public async Task User_rules_reject_bad_data_and_accept_good_data()
    {
        await ExpectPost("/api/Users", new { userName = "", password = "salasona" }, "userName", "not be empty");
        await ExpectPost("/api/Users", new { userName = new string('a', 51), password = "salasona" }, "userName", "50");
        await ExpectPost("/api/Users", new { userName = "uue.nimi", password = "" }, "password", "not be empty");
        await ExpectPost("/api/Users", new { userName = "uue.nimi", password = new string('b', 101) }, "password", "100");
        await ExpectPost("/api/Users", new { id = 999999, userName = "puudub", password = "salasona" }, "id", "ei leitud");

        var created = await PostOk("/api/Users", new { userName = "vali.kasutaja", password = "salasona" });
        var id = created.GetProperty("value").GetInt32();
        var updated = await PostOk("/api/Users", new { id, userName = "vali.muudetud", password = "uus" });
        Assert.Equal(id, updated.GetProperty("value").GetInt32());

        await ExpectError("/api/Users/0", "id", "greater than", HttpMethod.Delete);
        await ExpectError("/api/Users/999999", "id", "ei leitud", HttpMethod.Delete);
        var deleted = await _client.DeleteAsync("/api/Users/" + id);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task Team_rules_reject_bad_data_and_accept_good_data()
    {
        await ExpectPost("/api/Teams", new { name = "" }, "name", "not be empty");
        await ExpectPost("/api/Teams", new { name = new string('a', 101) }, "name", "100");
        await ExpectPost("/api/Teams", new { id = 999999, name = "Puudub" }, "id", "ei leitud");

        var created = await PostOk("/api/Teams", new { name = "Validator FC" });
        var id = created.GetProperty("value").GetInt32();
        var updated = await PostOk("/api/Teams", new { id, name = "Validator FC 2" });
        Assert.Equal(id, updated.GetProperty("value").GetInt32());

        await ExpectError("/api/Teams/0", "id", "greater than", HttpMethod.Delete);
        await ExpectError("/api/Teams/999999", "id", "ei leitud", HttpMethod.Delete);
        var deleted = await _client.DeleteAsync("/api/Teams/" + id);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task Tournament_rules_reject_bad_data_and_accept_good_data()
    {
        await ExpectPost("/api/Tournaments", new { name = "" }, "name", "not be empty");
        await ExpectPost("/api/Tournaments", new { name = new string('a', 151) }, "name", "150");
        await ExpectPost("/api/Tournaments", new { id = 999999, name = "Puudub" }, "id", "ei leitud");

        var created = await PostOk("/api/Tournaments", new { name = "Validator Liiga" });
        var id = created.GetProperty("value").GetInt32();
        await PostOk("/api/Tournaments", new { id, name = "Validator Liiga 2" });

        await ExpectError("/api/Tournaments/0", "id", "greater than", HttpMethod.Delete);
        await ExpectError("/api/Tournaments/999999", "id", "ei leitud", HttpMethod.Delete);
        var deleted = await _client.DeleteAsync("/api/Tournaments/" + id);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task Match_rules_reject_bad_data_and_accept_good_data()
    {
        await ExpectPost("/api/Matches", Match(team1Score: -1), "team1Score", "greater than or equal");
        await ExpectPost("/api/Matches", Match(team2Score: -2), "team2Score", "greater than or equal");
        await ExpectPost("/api/Matches", Match(roundId: 0), "roundId", "greater than");
        await ExpectPost("/api/Matches", Match(date: "0001-01-01T00:00:00"), "date", "not be empty");
        await ExpectPost("/api/Matches", Match(tournamentId: 0), "tournamentId", "greater than");
        await ExpectPost("/api/Matches", Match(tournamentId: 999999), "tournamentId", "ei leitud");
        await ExpectPost("/api/Matches", Match(team1Id: 0), "team1Id", "greater than");
        await ExpectPost("/api/Matches", Match(team1Id: 999999), "team1Id", "ei leitud");
        await ExpectPost("/api/Matches", Match(team2Id: 0), "team2Id", "greater than");
        await ExpectPost("/api/Matches", Match(team2Id: 999999), "team2Id", "ei leitud");
        await ExpectPost("/api/Matches", Match(team2Id: 1), "team2Id", "kaks erinevat");
        await ExpectPost("/api/Matches", Match(id: 999999), "id", "ei leitud");

        var created = await PostOk("/api/Matches", Match());
        var id = created.GetProperty("value").GetInt32();
        await PostOk("/api/Matches", Match(id: id, team1Score: 3));

        await ExpectError("/api/Matches/0", "id", "greater than", HttpMethod.Delete);
        await ExpectError("/api/Matches/999999", "id", "ei leitud", HttpMethod.Delete);
        var deleted = await _client.DeleteAsync("/api/Matches/" + id);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task Prediction_rules_reject_bad_data_and_accept_good_data()
    {
        var match = await GetValue("/api/Matches/1");
        var actual1 = match.GetProperty("team1Score").GetInt32();
        var actual2 = match.GetProperty("team2Score").GetInt32();

        await ExpectPost("/api/Predictions", Prediction(-1, 0, 0), "team1Score", "greater than or equal");
        await ExpectPost("/api/Predictions", Prediction(0, -1, 0), "team2Score", "greater than or equal");
        await ExpectPost("/api/Predictions", Prediction(actual1, actual2, 9), "points", "0, 2 või 5");
        await ExpectPost("/api/Predictions", Prediction(actual1, actual2, 0), "points", "ei vasta");
        await ExpectPost("/api/Predictions", Prediction(actual1, actual2, 5, matchId: 0), "matchId", "greater than");
        await ExpectPost("/api/Predictions", Prediction(actual1, actual2, 5, matchId: 999999), "matchId", "ei leitud");
        await ExpectPost("/api/Predictions", Prediction(actual1, actual2, 5, userId: 0), "userId", "greater than");
        await ExpectPost("/api/Predictions", Prediction(actual1, actual2, 5, userId: 999999), "userId", "ei leitud");
        await ExpectPost("/api/Predictions", Prediction(actual1, actual2, 5, id: 999999), "id", "ei leitud");

        var created = await PostOk("/api/Predictions", Prediction(actual1, actual2, 5, userId: 2));
        var id = created.GetProperty("value").GetInt32();
        await PostOk("/api/Predictions", Prediction(actual1, actual2, 5, userId: 2, id: id));

        await ExpectError("/api/Predictions/0", "id", "greater than", HttpMethod.Delete);
        await ExpectError("/api/Predictions/999999", "id", "ei leitud", HttpMethod.Delete);
        var deleted = await _client.DeleteAsync("/api/Predictions/" + id);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task Scoreboard_rules_reject_bad_data_and_accept_good_data()
    {
        var existing = await GetValue("/api/Scoreboards/1");
        var userId = existing.GetProperty("userId").GetInt32();
        var tournamentId = existing.GetProperty("tournamentId").GetInt32();
        var id = existing.GetProperty("id").GetInt32();

        await ExpectPost("/api/Scoreboards", new { tournamentId, userId, score = -1 }, "score", "greater than or equal");
        await ExpectPost("/api/Scoreboards", new { tournamentId = 0, userId, score = 1 }, "tournamentId", "greater than");
        await ExpectPost("/api/Scoreboards", new { tournamentId = 999999, userId, score = 1 }, "tournamentId", "ei leitud");
        await ExpectPost("/api/Scoreboards", new { tournamentId, userId = 0, score = 1 }, "userId", "greater than");
        await ExpectPost("/api/Scoreboards", new { tournamentId, userId = 999999, score = 1 }, "userId", "ei leitud");
        await ExpectPost("/api/Scoreboards", new { tournamentId, userId, score = 4 }, "userId", "juba punktirida");
        await ExpectPost("/api/Scoreboards", new { id = 999999, tournamentId = 2, userId = 2, score = 1 }, "id", "ei leitud");

        var updated = await PostOk("/api/Scoreboards", new { id, tournamentId, userId, score = existing.GetProperty("score").GetInt32() });
        Assert.Equal(id, updated.GetProperty("value").GetInt32());

        var user = await PostOk("/api/Users", new { userName = "punkt.kasutaja", password = "salasona" });
        var newUserId = user.GetProperty("value").GetInt32();
        var created = await PostOk("/api/Scoreboards", new { tournamentId, userId = newUserId, score = 3 });
        var createdId = created.GetProperty("value").GetInt32();

        await ExpectError("/api/Scoreboards/0", "id", "greater than", HttpMethod.Delete);
        await ExpectError("/api/Scoreboards/999999", "id", "ei leitud", HttpMethod.Delete);
        var deleted = await _client.DeleteAsync("/api/Scoreboards/" + createdId);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        var deletedUser = await _client.DeleteAsync("/api/Users/" + newUserId);
        Assert.Equal(HttpStatusCode.OK, deletedUser.StatusCode);
    }

    [Fact]
    public async Task Team_files_save_list_get_and_delete()
    {
        await ExpectFile("/api/Teams/0/files", "logo.png", new byte[] { 1, 2, 3 }, "teamId", "greater than");
        await ExpectFile("/api/Teams/999999/files", "logo.png", new byte[] { 1, 2, 3 }, "teamId", "ei leitud");
        await ExpectFile("/api/Teams/1/files", "logo.txt", new byte[] { 1, 2, 3 }, "fileName", "png, jpg");
        await ExpectFile("/api/Teams/1/files", "logo.png", Array.Empty<byte>(), "content", "tühi");

        var withoutFile = new MultipartFormDataContent();
        withoutFile.Add(new StringContent("märkus"), "note");
        var empty = await _client.PostAsync("/api/Teams/1/files", withoutFile);
        await ExpectBody(empty, "fileName", "not be empty");

        var bytes = new byte[] { 9, 8, 7, 6 };
        var added = await SendFile("/api/Teams/1/files", "logo.png", bytes);
        Assert.Equal(HttpStatusCode.OK, added.StatusCode);
        var second = await SendFile("/api/Teams/1/files", "badge.jpg", new byte[] { 4, 5 });
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);

        var list = await GetValue("/api/Teams/1/files");
        var names = list.EnumerateArray().Select(item => item.GetString()).ToList();
        Assert.Contains("logo.png", names);
        Assert.Contains("badge.jpg", names);

        var file = await _client.GetAsync("/api/Teams/1/files/logo.png");
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal("image/png", file.Content.Headers.ContentType?.MediaType);
        Assert.Equal(bytes, await file.Content.ReadAsByteArrayAsync());

        await ExpectError("/api/Teams/0/files", "teamId", "greater than");
        await ExpectError("/api/Teams/999999/files/logo.png", "teamId", "ei leitud");

        var missing = await _client.GetAsync("/api/Teams/1/files/puudub.png");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var deleted = await _client.DeleteAsync("/api/Teams/1/files/logo.png");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        var afterDelete = await _client.GetAsync("/api/Teams/1/files/logo.png");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);

        using (var scope = _factory.Services.CreateScope())
        {
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var blocked = await mediator.Send(new DeleteFileCommand
            {
                TeamId = 1,
                FileName = "../secret.png"
            });
            Assert.Contains("kausta", blocked.PropertyErrors["FileName"], StringComparison.OrdinalIgnoreCase);

            var blockedAdd = await mediator.Send(new AddFileCommand
            {
                TeamId = 1,
                FileName = "../secret.png",
                Content = new byte[] { 1 }
            });
            Assert.Contains("kausta", blockedAdd.PropertyErrors["FileName"], StringComparison.OrdinalIgnoreCase);
        }

        var deletedBadge = await _client.DeleteAsync("/api/Teams/1/files/badge.jpg");
        Assert.Equal(HttpStatusCode.OK, deletedBadge.StatusCode);
    }

    private static object Match(
        int? id = null,
        string? date = "2026-05-01T18:00:00",
        int tournamentId = 1,
        int team1Id = 1,
        int team2Id = 2,
        int team1Score = 1,
        int team2Score = 0,
        int roundId = 3)
    {
        return new { id, date, tournamentId, team1Id, team2Id, team1Score, team2Score, roundId };
    }

    private static object Prediction(
        int team1Score,
        int team2Score,
        int points,
        int matchId = 1,
        int userId = 1,
        int? id = null)
    {
        return new { id, team1Score, team2Score, points, matchId, userId };
    }

    private async Task<JsonElement> GetValue(string url)
    {
        var response = await _client.GetAsync(url);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.GetProperty("value").Clone();
    }

    private async Task<JsonElement> PostOk(string url, object body)
    {
        var response = await _client.PostAsync(url, Json(body));
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, text);
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    private async Task ExpectPost(string url, object body, string property, string message)
    {
        var response = await _client.PostAsync(url, Json(body));
        await ExpectBody(response, property, message);
    }

    private async Task ExpectError(string url, string property, string message, HttpMethod? method = null)
    {
        var request = new HttpRequestMessage(method ?? HttpMethod.Get, url);
        var response = await _client.SendAsync(request);
        await ExpectBody(response, property, message);
    }

    private async Task ExpectFile(string url, string fileName, byte[] bytes, string property, string message)
    {
        var response = await SendFile(url, fileName, bytes);
        await ExpectBody(response, property, message);
    }

    private async Task<HttpResponseMessage> SendFile(string url, string fileName, byte[] bytes)
    {
        if (bytes.Length == 0)
        {
            var boundary = "----emptyfile";
            var raw = "--" + boundary + "\r\n"
                + "Content-Disposition: form-data; name=\"file\"; filename=\"" + fileName + "\"\r\n"
                + "Content-Type: application/octet-stream\r\n\r\n"
                + "\r\n--" + boundary + "--\r\n";
            var empty = new StringContent(raw);
            empty.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data; boundary=" + boundary);
            return await _client.PostAsync(url, empty);
        }

        var form = new MultipartFormDataContent();
        var content = new ByteArrayContent(bytes);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        form.Add(content, "file", fileName);
        return await _client.PostAsync(url, form);
    }

    private static StringContent Json(object body)
    {
        return new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
    }

    private static async Task ExpectBody(HttpResponseMessage response, string property, string message)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.BadRequest, body);
        using var document = JsonDocument.Parse(body);
        Assert.True(document.RootElement.TryGetProperty("propertyErrors", out var errors), body);
        Assert.True(errors.TryGetProperty(property, out var text), body);
        Assert.Contains(message, text.GetString(), StringComparison.OrdinalIgnoreCase);
    }
}
