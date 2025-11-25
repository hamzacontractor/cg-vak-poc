using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using POC.Application.Behaviors;
using Xunit;

namespace POC.Application.Tests.Behaviors;

public class ValidationBehaviorTests
{
    public class TestRequest : IRequest<TestResponse>
    {
        public string Value { get; set; } = string.Empty;
    }

    public class TestResponse
    {
        public string Result { get; set; } = string.Empty;
    }

    public class TestRequestValidator : AbstractValidator<TestRequest>
    {
        public TestRequestValidator()
        {
            RuleFor(x => x.Value).NotEmpty().WithMessage("Value is required");
        }
    }

    [Fact]
    public async Task Handle_WithNoValidators_CallsNext()
    {
        // Arrange
        var validators = new List<IValidator<TestRequest>>();
        var mockLogger = new Mock<ILogger<ValidationBehavior<TestRequest, TestResponse>>>();
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators, mockLogger.Object);

        var request = new TestRequest { Value = "test" };
        var expectedResponse = new TestResponse { Result = "success" };

        // Act
        var result = await behavior.Handle(request, async (ct) => await Task.FromResult(expectedResponse), CancellationToken.None);

        // Assert
        result.Should().Be(expectedResponse);
    }

    [Fact]
    public async Task Handle_WithValidRequest_CallsNext()
    {
        // Arrange
        var validators = new List<IValidator<TestRequest>> { new TestRequestValidator() };
        var mockLogger = new Mock<ILogger<ValidationBehavior<TestRequest, TestResponse>>>();
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators, mockLogger.Object);

        var request = new TestRequest { Value = "test" };
        var expectedResponse = new TestResponse { Result = "success" };

        // Act
        var result = await behavior.Handle(request, async (ct) => await Task.FromResult(expectedResponse), CancellationToken.None);

        // Assert
        result.Should().Be(expectedResponse);
    }

    [Fact]
    public async Task Handle_WithInvalidRequest_ThrowsValidationException()
    {
        // Arrange
        var validators = new List<IValidator<TestRequest>> { new TestRequestValidator() };
        var mockLogger = new Mock<ILogger<ValidationBehavior<TestRequest, TestResponse>>>();
        var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators, mockLogger.Object);

        var request = new TestRequest { Value = "" };

        // Act
        Func<Task> act = async () => await behavior.Handle(request, async (ct) => await Task.FromResult(new TestResponse()), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
    }
}
