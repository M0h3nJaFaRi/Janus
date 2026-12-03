using System.Net;
using System.Net.Http.Json;

namespace Janus.Api.IntegrationTests;

public sealed class ApiSmokeTests : IClassFixture<JanusApiWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ApiSmokeTests(JanusApiWebApplicationFactory factory)
    {
        _client = factory.CreateClient(new()
        {
            BaseAddress = new Uri("http://localhost/janus/api/"),
            AllowAutoRedirect = false,
        });
        _client.DefaultRequestHeaders.Add("X-API-Key", "mobile-app-sample-key-1");
    }

    [Fact]
    public async Task Health_live_returns_ok()
    {
        var response = await _client.GetAsync("health/live");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Version_returns_metadata()
    {
        var response = await _client.GetAsync("version");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        Assert.NotNull(json);
        Assert.True(json.ContainsKey("version"));
    }

    [Fact]
    public async Task OpenApi_document_is_served()
    {
        var response = await _client.GetAsync("swagger/v1/swagger.json");
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("/api/v1/ledgers", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("/api/v1/ledgers/{ledgerId}/accounts", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("/api/v1/ledgers/{ledgerId}/transactions", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("/api/v1/platform/currencies", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("/api/v1/client/settings/schema", body, StringComparison.OrdinalIgnoreCase);
    }
}