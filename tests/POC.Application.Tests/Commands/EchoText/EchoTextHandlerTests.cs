using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using POC.Application.Commands.EchoText;
using POC.Domain.Services;
using POC.Domain.ValueObjects;
using Xunit;

namespace POC.Application.Tests.Commands.EchoText;

public class EchoTextHandlerTests
{
    private readonly Mock<ITextValidator> _mockValidator;
    private readonly Mock<ILogger<EchoTextHandler>> _mockLogger;
    private readonly EchoTextHandler _handler;

    public EchoTextHandlerTests()
    {
        _mockValidator = new Mock<ITextValidator>();
        _mockLogger = new Mock<ILogger<EchoTextHandler>>();
        _handler = new EchoTextHandler(_mockValidator.Object, _mockLogger.Object);
    }

    [Theory]
    [InlineData("Hello World")]
    [InlineData("Test123")]
    public async Task Handle_WithValidCommand_ReturnsEchoedText(string text)
    {
        // Arrange
        var command = new EchoTextCommand { Text = text };
        _mockValidator.Setup(v => v.IsValid(It.IsAny<TextInput>())).Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Text.Should().Be(text);
        result.Timestamp.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_WhenValidationFails_ThrowsException()
    {
        // Arrange
        var command = new EchoTextCommand { Text = "Valid123" };
        _mockValidator.Setup(v => v.IsValid(It.IsAny<TextInput>())).Returns(false);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Text validation failed.");
    }

    [Fact]
    public async Task Handle_WithInvalidText_ThrowsException()
    {
        // Arrange - using special characters that TextInput.Create will reject
        var command = new EchoTextCommand { Text = "Invalid@Text!" };

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Only alphanumeric characters and spaces are allowed.");
    }
}
