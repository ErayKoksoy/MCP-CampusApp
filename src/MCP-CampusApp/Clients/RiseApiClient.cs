using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol;

namespace MCP_CampusApp.Clients;

public sealed class RiseApiClient(HttpClient http, IConfiguration config,
    IHttpContextAccessor context) : IRiseApiClient
{
    public Task<JsonElement> GetPublicAsync(string path, CancellationToken ct) =>
        SendAsync(path, null, ct);

    // Use a token that was swapped just for Campus App.
    public async Task<JsonElement> GetPersonalAsync(string path, CancellationToken ct) =>
        await SendAsync(path, await ExchangeTokenAsync(ct), ct);

    private async Task<JsonElement> SendAsync(string path, string? token, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await http.SendAsync(request, ct);

        // McpException messages reach the AI, so it can tell the user what's wrong.
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new McpException("Token is missing or expired. Please sign in again.");
        if (response.StatusCode == HttpStatusCode.Forbidden)
            throw new McpException("You did not allow this yet. Please sign in again and allow it.");
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new McpException("Nothing found.");
        if (!response.IsSuccessStatusCode)
            throw new McpException($"Campus App returned {(int)response.StatusCode}.");

        // Campus App wraps every answer in "value".
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        return body.GetProperty("value");
    }

    // Swap the user's token for one we can use on Campus App.
    private async Task<string> ExchangeTokenAsync(CancellationToken ct)
    {
        // The token the MCP client sent us. JwtBearer already checked it.
        var header = context.HttpContext!.Request.Headers.Authorization.ToString();
        var userToken = AuthenticationHeaderValue.Parse(header).Parameter!;

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "urn:ietf:params:oauth:grant-type:token-exchange",
            ["client_id"] = CampusSettings.McpServer,
            ["client_secret"] = config["Rise:ClientSecret"]!,
            ["subject_token"] = userToken,
            ["subject_token_type"] = "urn:ietf:params:oauth:token-type:access_token"
        });

        using var response = await http.PostAsync("/connect/token", form, ct);
        if (!response.IsSuccessStatusCode)
            throw new McpException("Could not get a token for Campus App. Please sign in again.");

        var body = await response.Content.ReadFromJsonAsync<TokenResponse>(ct);
        return body!.AccessToken;
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken);
}
