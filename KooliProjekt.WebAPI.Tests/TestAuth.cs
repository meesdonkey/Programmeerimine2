using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace KooliProjekt.WebAPI.Tests;

internal static class TestAuth
{
    public static string Login(HttpClient client, string userName, string password)
    {
        var body = new StringContent(
            JsonSerializer.Serialize(new { userName, password }),
            Encoding.UTF8,
            "application/json");
        var response = client.PostAsync("/api/Auth", body).GetAwaiter().GetResult();
        var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Sisselogimine ebaõnnestus: " + json);
        }

        using var document = JsonDocument.Parse(json);
        var token = document.RootElement.GetProperty("value").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return token;
    }
}
