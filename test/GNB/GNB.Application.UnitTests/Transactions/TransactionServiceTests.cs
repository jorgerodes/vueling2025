using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using GNB.Application.Transactions;
using GNB.Domain.Abstractions;
using GNB.Domain.Rate;
using GNB.Domain.Shared;
using GNB.Domain.Transaction;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace GNB.Application.UnitTests.Transactions
{
    public class TransactionsServiceTests
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IRateRepository _rateRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TransactionsService> _logger;
        private readonly DateTime _utcNow = DateTime.UtcNow;

        public TransactionsServiceTests()
        {
            _transactionRepository = Substitute.For<ITransactionRepository>();
            _rateRepository = Substitute.For<IRateRepository>();
            _unitOfWork = Substitute.For<IUnitOfWork>();
            _logger = Substitute.For<ILogger<TransactionsService>>();
        }

        [Fact]
        public async Task ReplaceAllAsync_returns_0_when_dtos_is_null()
        {
            var service = new TransactionsService(_logger, _transactionRepository, _rateRepository, _unitOfWork);

            int result = await service.ReplaceAllAsync(null!, _utcNow);

            result.Should().Be(0);
            await _transactionRepository.DidNotReceive().DeleteAllAsync(Arg.Any<CancellationToken>());
            await _transactionRepository.DidNotReceive().AddRangeAsync(Arg.Any<IReadOnlyList<Transaction>>(), Arg.Any<CancellationToken>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ReplaceAllAsync_returns_0_when_dtos_is_empty()
        {
            var service = new TransactionsService(_logger, _transactionRepository, _rateRepository, _unitOfWork);
            var empty = new List<TransactionDto>();

            int result = await service.ReplaceAllAsync(empty, _utcNow);

            result.Should().Be(0);
            await _transactionRepository.DidNotReceive().DeleteAllAsync(Arg.Any<CancellationToken>());
            await _transactionRepository.DidNotReceive().AddRangeAsync(Arg.Any<IReadOnlyList<Transaction>>(), Arg.Any<CancellationToken>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ReplaceAllAsync_deletes_adds_and_saves_when_dtos_are_valid()
        {
            var service = new TransactionsService(_logger, _transactionRepository, _rateRepository, _unitOfWork);

            var when = new DateTime(2025, 10, 19, 12, 0, 0, DateTimeKind.Utc);
            var dtos = new List<TransactionDto>
            {
                new("T2006", 10.00m, "USD"),
                new("T2006", 7.63m, "EUR"),
            };

            int result = await service.ReplaceAllAsync(dtos, when);

            result.Should().Be(2);
            await _transactionRepository.Received(1).DeleteAllAsync(Arg.Any<CancellationToken>());
            await _transactionRepository.Received(1).AddRangeAsync(
                Arg.Is<IReadOnlyList<Transaction>>(l => l.Count == 2),
                Arg.Any<CancellationToken>());
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ReplaceAllAsync_propagates_DomainException_from_mapping()
        {
            var service = new TransactionsService(_logger, _transactionRepository, _rateRepository, _unitOfWork);

            var invalidDtos = new List<TransactionDto> { new("X001", 10.00m, "BAD") };

            Func<Task> act = async () => await service.ReplaceAllAsync(invalidDtos, _utcNow);

            await act.Should().ThrowAsync<DomainException>();
            await _transactionRepository.DidNotReceive().DeleteAllAsync(Arg.Any<CancellationToken>());
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task GetAllAsync_delegates_to_repository()
        {
            var service = new TransactionsService(_logger, _transactionRepository, _rateRepository, _unitOfWork);

            var eur = Currency.FromCode("EUR");
            var sku = new Sku("T2006");
            var expected = new List<Transaction>
            {
                Transaction.Create(sku, new Money(10.00m, eur), _utcNow)
            };

            _transactionRepository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(expected);

            var result = await service.GetAllAsync();

            result.Should().BeSameAs(expected);
            await _transactionRepository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task GetBySkuInEurAsync_converts_correctly_to_EUR_and_sums_total()
        {
            var service = new TransactionsService(_logger, _transactionRepository, _rateRepository, _unitOfWork);

            var eur = Currency.FromCode("EUR");
            var usd = Currency.FromCode("USD");

            var sku = new Sku("T2006");

            var transactions = new List<Transaction>
            {
                Transaction.Create(sku, new Money(10.00m, usd), _utcNow),
                Transaction.Create(sku, new Money(7.63m, eur), _utcNow)
            };

            var rates = new List<Rate>
            {
                Rate.Create(usd, eur, new Ratio(0.736m), _utcNow),
                Rate.Create(eur, usd, new Ratio(1.359m), _utcNow)
            };

            _transactionRepository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(transactions);
            _rateRepository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(rates);

            var (transactionsInEur, totalEur) = await service.GetBySkuInEurAsync("T2006");

            transactionsInEur.Should().HaveCount(2);
            totalEur.Amount.Should().Be(14.99m); 
            totalEur.Currency.Should().Be(Currency.Eur);
        }
    }
}
