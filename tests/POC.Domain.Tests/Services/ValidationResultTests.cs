using FluentAssertions;
using POC.Domain.Services;
using Xunit;

namespace POC.Domain.Tests.Services;

public class ValidationResultTests
{
    [Fact]
    public void Success_CreatesValidResult()
    {
        // Act
        var result = ValidationResult.Success();

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Failure_WithErrors_CreatesInvalidResult()
    {
        // Act
        var result = ValidationResult.Failure("Error 1", "Error 2");

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(2);
    }
}
