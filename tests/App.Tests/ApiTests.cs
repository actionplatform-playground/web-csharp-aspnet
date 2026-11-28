using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace App.Tests;

public class ApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> factory = new();

    public void Dispose() => factory.Dispose();

    private static StringContent Json(string body) => new(body, Encoding.UTF8, "application/json");

    [Fact]
    public async Task HealthReportsOkAndVersion()
    {
        var response = await factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new Health("ok", Endpoints.Version), await response.Content.ReadFromJsonAsync<Health>());
    }

    [Fact]
    public async Task ItemsStartEmpty()
    {
        var items = await factory.CreateClient().GetFromJsonAsync<List<Item>>("/api/v1/items");

        Assert.Empty(items!);
    }

    [Fact]
    public async Task CreateThenGetAndList()
    {
        var client = factory.CreateClient();

        var created = await client.PostAsync("/api/v1/items", Json("""{"name":" first "}"""));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var item = await created.Content.ReadFromJsonAsync<Item>();
        Assert.Equal(new Item(1, "first"), item);

        Assert.Equal(item, await client.GetFromJsonAsync<Item>("/api/v1/items/1"));
        Assert.Equal([item], await client.GetFromJsonAsync<List<Item>>("/api/v1/items"));
    }

    [Theory]
    [InlineData("""{"name":"  "}""")]
    [InlineData("""{}""")]
    public async Task CreateRejectsBlankName(string body)
    {
        var response = await factory.CreateClient().PostAsync("/api/v1/items", Json(body));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("name is required", json.RootElement.GetProperty("error").GetString());
    }

    [Fact]
    public async Task CreateRejectsLongName()
    {
        var response = await factory.CreateClient()
            .PostAsync("/api/v1/items", Json("{\"name\":\"" + new string('a', 41) + "\"}"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task CreateRejectsBadJson()
    {
        var response = await factory.CreateClient().PostAsync("/api/v1/items", Json("nope"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("42")]
    [InlineData("abc")]
    public async Task UnknownItemIsNotFound(string id)
    {
        var response = await factory.CreateClient().GetAsync($"/api/v1/items/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
