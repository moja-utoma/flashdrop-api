using Flashdrop.Domain.Common;

namespace Flashdrop.UnitTests.Domain.Common;

public class ResultTests
{
    private static readonly Error TestError = Error.NotFound("Test.NotFound", "Test item was not found.");

    [Fact]
    public void Success_HasNoError()
    {
        // Act
        var result = Result.Success();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(Error.None, result.Error);
    }

    [Fact]
    public void Failure_CarriesError()
    {
        // Act
        var result = Result.Failure(TestError);

        // Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(TestError, result.Error);
    }

    [Fact]
    public void Failure_Throws_WhenErrorIsNone()
    {
        // Act + Assert
        Assert.Throws<ArgumentException>(() => Result.Failure(Error.None));
    }

    [Fact]
    public void SuccessOfT_ExposesValue()
    {
        // Act
        var result = Result.Success(42);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void FailureOfT_CarriesError()
    {
        // Act
        var result = Result.Failure<int>(TestError);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(TestError, result.Error);
    }

    [Fact]
    public void FailureOfT_ThrowsInvalidOperation_WhenValueIsRead()
    {
        // Arrange
        var result = Result.Failure<int>(TestError);

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }
}
