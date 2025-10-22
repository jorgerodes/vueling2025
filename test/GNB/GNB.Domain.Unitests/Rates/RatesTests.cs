using Xunit;
using GNB.Domain.Unitests.Rates;
using RateEntity = GNB.Domain.Rate.Rate;
using FluentAssertions;
namespace GNB.Domain.Unitests.Rates;

public class RatesTests
{
    [Fact]
    public void Create_Should_SetPropertyValues()
    {
        //Arrange --> MockFile RateMock

        //Act

        var rate = RateEntity.Create(RateMock.From, RateMock.To, RateMock.Ratio, RateMock.CreatedAtUtc);

        //Assert
        rate.Id.Value.Should().NotBeEmpty();
        rate.From.Should().Be(RateMock.From);
        rate.To.Should().Be(RateMock.To);
        rate.Ratio.Should().Be(RateMock.Ratio);
        rate.CreatedAtUtc.Should().Be(RateMock.CreatedAtUtc);

    }

}
