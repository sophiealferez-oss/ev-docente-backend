using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Tests.Fixtures;

namespace Tests.IntegrationTests;

public abstract class BaseIntegrationTest : IAsyncLifetime
{
    protected HttpClient Client = null!;
    protected CustomWebApplicationFactory Factory = null!;
    protected readonly JsonSerializerOptions JsonOptions;

    protected BaseIntegrationTest()
    {
        JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public Task InitializeAsync()
    {
        // Create a new factory for each test to ensure isolated database
        Factory = new CustomWebApplicationFactory();
        Client = Factory.CreateClient();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        Client?.Dispose();
        await Factory.DisposeAsync();
    }

    protected async Task<T?> GetAsync<T>(string url)
    {
        var response = await Client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
    }

    protected async Task<HttpResponseMessage> GetResponseAsync(string url)
    {
        return await Client.GetAsync(url);
    }

    protected async Task<(HttpResponseMessage Response, T? Data)> PostAsync<T>(string url, object content)
    {
        var response = await Client.PostAsJsonAsync(url, content, JsonOptions);
        T? data = default;
        if (response.IsSuccessStatusCode)
        {
            try
            {
                data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
            }
            catch { }
        }
        return (response, data);
    }

    protected async Task<HttpResponseMessage> PostAsync(string url, object content)
    {
        return await Client.PostAsJsonAsync(url, content, JsonOptions);
    }

    protected async Task<HttpResponseMessage> PutAsync(string url, object content)
    {
        return await Client.PutAsJsonAsync(url, content, JsonOptions);
    }

    protected async Task<HttpResponseMessage> DeleteAsync(string url)
    {
        return await Client.DeleteAsync(url);
    }

    protected void AssertSuccess(HttpResponseMessage response)
    {
        response.StatusCode.Should().BeOneOf(
            HttpStatusCode.OK, 
            HttpStatusCode.Created, 
            HttpStatusCode.NoContent);
    }

    protected void AssertCreated(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    protected void AssertOk(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    protected void AssertNoContent(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    protected void AssertBadRequest(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    protected void AssertNotFound(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
