using FluentAssertions;
using GNB.Domain.Rate;
using GNB.Domain.Unitests.Transactions;
using Xunit;
using TransactionEntity = GNB.Domain.Transaction.Transaction;
namespace GNB.Domain.Unitests.Transactions;

public class TransactionsTests
{
    [Fact]
    public void Create_Should_SetPropertyValues()
    {
        //Arrange --> MockFile TransactionMock

        //Act

        var transaction = TransactionEntity.Create(TransactionMock.Sku, TransactionMock.Amount, TransactionMock.CreatedAtUtc);

        //Assert
        transaction.Id.Value.Should().NotBeEmpty();
        transaction.Sku.Should().Be(TransactionMock.Sku);
        transaction.Amount.Should().Be(TransactionMock.Amount);
        transaction.CreatedAtUtc.Should().Be(TransactionMock.CreatedAtUtc);

    }

}
