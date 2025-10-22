using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using GNB.Application.Rates;
using GNB.Domain.Abstractions;
using GNB.Domain.Rate;
using GNB.Domain.Shared;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace GNB.Application.UnitTests.Rates
{
    public class RatesServiceTests
    {
       
        private readonly IRateRepository _rateRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RatesService> _logger;

        private readonly DateTime _utcNow = DateTime.UtcNow;

        public RatesServiceTests()
        {
            _rateRepository = Substitute.For<IRateRepository>();
            _unitOfWork = Substitute.For<IUnitOfWork>();
            _logger = Substitute.For<ILogger<RatesService>>();
        }

        [Fact]
        public async Task ReplaceAllAsync_returns_0_when_dtos_is_null()
        {
            var service = new RatesService(_logger, _rateRepository, _unitOfWork);

            int result = await service.ReplaceAllAsync(null!);

            result.Should().Be(0);
            await _rateRepository.DidNotReceive().DeleteAllAsync(Arg.Any<CancellationToken>());
            await _rateRepository.DidNotReceive().AddRangeAsync(Arg.Any<IReadOnlyList<Rate>>(), Arg.Any<CancellationToken>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ReplaceAllAsync_returns_0_when_dtos_is_empty()
        {
            var service = new RatesService(_logger, _rateRepository, _unitOfWork);
            var empty = new List<RateDto>();

            int result = await service.ReplaceAllAsync(empty);

            result.Should().Be(0);
            await _rateRepository.DidNotReceive().DeleteAllAsync(Arg.Any<CancellationToken>());
            await _rateRepository.DidNotReceive().AddRangeAsync(Arg.Any<IReadOnlyList<Rate>>(), Arg.Any<CancellationToken>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ReplaceAllAsync_deletes_adds_and_saves_when_dtos_are_valid()
        {
            var service = new RatesService(_logger, _rateRepository, _unitOfWork);

            var when = new DateTime(2025, 10, 19, 12, 0, 0, DateTimeKind.Utc);
            var dtos = new List<RateDto>
            {
                new("EUR","USD",0.89m),
                new("USD","EUR",1.12m),
            };

            int result = await service.ReplaceAllAsync(dtos, when);

            result.Should().Be(2);
            await _rateRepository.Received(1).DeleteAllAsync(Arg.Any<CancellationToken>());
            await _rateRepository.Received(1).AddRangeAsync(
                Arg.Is<IReadOnlyList<Rate>>(list => list.Count == 2),
                Arg.Any<CancellationToken>());
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ReplaceAllAsync_propagates_DomainException_from_mapping()
        {
            var service = new RatesService(_logger, _rateRepository, _unitOfWork);

            // invalid currency code "BAD"
            var invalidDtos = new List<RateDto> { new("BAD", "USD", 0.50m) };

            Func<Task> act = async () => await service.ReplaceAllAsync(invalidDtos);

            await act.Should().ThrowAsync<DomainException>();
            await _rateRepository.DidNotReceive().DeleteAllAsync(Arg.Any<CancellationToken>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task GetAllAsync_delegates_to_repository()
        {
            var service = new RatesService(_logger, _rateRepository, _unitOfWork);

            var eur = Currency.FromCode("EUR");
            var usd = Currency.FromCode("USD");
            var expected = new List<Rate> { Rate.Create(eur, usd, new Ratio(89), _utcNow) }; // random

            _rateRepository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(expected);

            var result = await service.GetAllAsync();

            result.Should().BeSameAs(expected);
            await _rateRepository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
        }
    }
}
