using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using POC.API.Models.Requests;
using POC.API.Models.Responses;
using POC.Domain.Constants;
using Xunit;

namespace POC.API.Tests.Controllers;

public class TextControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TextControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Echo_WithValidText_ReturnsOk()
    {
        // Arrange
        var request = new EchoTextRequest { Text = "Abcd 123" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/text/echo", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<EchoTextResponse>();
        result.Should().NotBeNull();
        result!.EchoedText.Should().Be("Abcd 123");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Echo_WithEmptyText_ReturnsBadRequest(string emptyText)
    {
        // Arrange
        var request = new EchoTextRequest { Text = emptyText };

        // Act
        var response = await _client.PostAsJsonAsync("/api/text/echo", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("Hello@World")]
    [InlineData("Test#123")]
    public async Task Echo_WithSpecialCharacters_ReturnsBadRequest(string invalidText)
    {
        // Arrange
        var request = new EchoTextRequest { Text = invalidText };

        // Act
        var response = await _client.PostAsJsonAsync("/api/text/echo", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Echo_WithTextTooLong_ReturnsBadRequest()
    {
        // Arrange
        var longText = new string('a', TextValidationConstants.MaxTextLength + 1);
        var request = new EchoTextRequest { Text = longText };

        // Act
        var response = await _client.PostAsJsonAsync("/api/text/echo", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
