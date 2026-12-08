using OnlineElectronicsStore.BuildingBlocks.Domain;
using Xunit;

namespace OnlineElectronicsStore.Tests.Domain;

public class ResultTests
{
    [Fact]
    public void Success_has_value_and_no_error()
    {
        var result = Result<string>.Success("ok");

        Assert.True(result.IsSuccess);
        Assert.Equal("ok", result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_has_error_and_no_value()
    {
        var result = Result<string>.Failure(Error.Validation("некорректные данные"));

        Assert.True(result.IsFailure);
        Assert.Equal("validation", result.Error!.Code);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }
}
