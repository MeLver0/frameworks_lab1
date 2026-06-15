using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using StudyTasks.Api.Dtos;
using Xunit;

namespace StudyTasks.Tests.Integration;

public class ItemApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ItemApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_Creates_Item()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new CreateItemRequest
        {
            Title = "Integration test item",
            Subject = "Integration",
            Difficulty = 3,
            EstimatedMinutes = 60,
            IsCompleted = false
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/items", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<ItemResponse>();
        Assert.NotNull(created);
        Assert.True(created!.Id > 0);
        Assert.Equal(request.Title, created.Title);
    }

    [Fact]
    public async Task Post_Then_GetById_Returns_Same_Item()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new CreateItemRequest
        {
            Title = "Integration get item",
            Subject = "Integration",
            Difficulty = 2,
            EstimatedMinutes = 30,
            IsCompleted = false
        };

        // Act
        var postResponse = await client.PostAsJsonAsync("/api/items", request);
        postResponse.EnsureSuccessStatusCode();
        var created = await postResponse.Content.ReadFromJsonAsync<ItemResponse>();
        Assert.NotNull(created);

        var getResponse = await client.GetAsync($"/api/items/{created!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetched = await getResponse.Content.ReadFromJsonAsync<ItemResponse>();
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched!.Id);
        Assert.Equal(created.Title, fetched.Title);
        Assert.Equal(created.Subject, fetched.Subject);
    }

    [Fact]
    public async Task Get_NonExisting_Id_Returns_404_With_Error()
    {
        // Arrange
        var client = _factory.CreateClient();
        var nonExistingId = 999999;

        // Act
        var response = await client.GetAsync($"/api/items/{nonExistingId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        Assert.Equal("item_not_found", root.GetProperty("errorCode").GetString());
        Assert.True(root.TryGetProperty("requestId", out var requestIdElement));
        Assert.False(string.IsNullOrWhiteSpace(requestIdElement.GetString()));
    }

    [Fact]
    public async Task Error_Response_Contains_RequestId()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Сгенерируем ошибку валидации: пустой Title
        var invalidRequest = new
        {
            title = "   ",
            subject = "Integration",
            difficulty = 3,
            estimatedMinutes = 60,
            isCompleted = false
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/items", invalidRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        Assert.True(root.TryGetProperty("requestId", out var requestIdElement));
        Assert.False(string.IsNullOrWhiteSpace(requestIdElement.GetString()));
    }
}

