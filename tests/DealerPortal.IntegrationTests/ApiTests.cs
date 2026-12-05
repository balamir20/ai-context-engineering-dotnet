using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
namespace DealerPortal.IntegrationTests;

public sealed class ApiTests
{
    private static WebApplicationFactory<Program> Factory() => new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));

    private static HttpClient Client(WebApplicationFactory<Program> factory, string token)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Fact]
    public async Task Products_ReturnsActiveProducts()
    {
        using var factory = Factory();
        using var client = Client(factory, "dealer-one-demo");
        using var response = await client.GetAsync("/api/products");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(2, json.RootElement.GetArrayLength());
        Assert.DoesNotContain(json.RootElement.EnumerateArray(), p => p.GetProperty("id").GetInt32() == 103);
    }

    [Fact]
    public async Task Orders_AreScopedToAuthenticatedDealer()
    {
        using var factory = Factory();
        using var one = Client(factory, "dealer-one-demo");
        using var two = Client(factory, "dealer-two-demo");
        using var first = JsonDocument.Parse(await one.GetStringAsync("/api/orders"));
        using var second = JsonDocument.Parse(await two.GetStringAsync("/api/orders"));
        Assert.Equal(1, first.RootElement.GetArrayLength());
        Assert.Equal(1, second.RootElement.GetArrayLength());
        Assert.Equal(1, first.RootElement[0].GetProperty("dealerId").GetInt32());
        Assert.Equal(2, second.RootElement[0].GetProperty("dealerId").GetInt32());
    }

    [Fact]
    public async Task OrderDetails_DoesNotAllowCrossDealerAccess()
    {
        using var factory = Factory();
        using var client = Client(factory, "dealer-one-demo");
        using var response = await client.GetAsync("/api/orders/2?dealerId=2");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Cancel_OwnOrder_Succeeds()
    {
        using var factory = Factory();
        using var client = Client(factory, "dealer-one-demo");
        using var response = await client.PostAsync("/api/orders/1/cancel", null);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await client.GetStringAsync("/api/orders"));
        Assert.Equal("Cancelled", json.RootElement[0].GetProperty("status").GetString());
    }

    [Fact]
    public async Task CreateOrder_WithMultipleLines_CreatesOrderForAuthenticatedDealer()
    {
        using var factory = Factory();
        using var client = Client(factory, "dealer-one-demo");
        using var content = new StringContent(
            "{\"lines\":[{\"productId\":101,\"quantity\":2},{\"productId\":102,\"quantity\":1}]}",
            Encoding.UTF8, "application/json");

        using var response = await client.PostAsync("/api/orders", content);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var created = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(1, created.RootElement.GetProperty("dealerId").GetInt32());
        Assert.Equal("Pending", created.RootElement.GetProperty("status").GetString());
        Assert.Equal(2750m, created.RootElement.GetProperty("total").GetDecimal());

        using var details = JsonDocument.Parse(await client.GetStringAsync(
            $"/api/orders/{created.RootElement.GetProperty("id").GetInt32()}?dealerId=1"));
        Assert.Equal(2, details.RootElement.GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task CreateOrder_WithoutLines_ReturnsBadRequest()
    {
        using var factory = Factory();
        using var client = Client(factory, "dealer-one-demo");
        using var content = new StringContent("{\"lines\":[]}", Encoding.UTF8, "application/json");

        using var response = await client.PostAsync("/api/orders", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var nullLineContent = new StringContent("{\"lines\":[null]}", Encoding.UTF8, "application/json");
        using var nullLineResponse = await client.PostAsync("/api/orders", nullLineContent);

        Assert.Equal(HttpStatusCode.BadRequest, nullLineResponse.StatusCode);
    }
}
