namespace GNB.Api.Contracts.Transactions;


public sealed record ProductTransactionsInEurResponseDto(
    string Sku,
    IReadOnlyList<TransactionInEurItem> Items,
    decimal TotalEur,
    string Currency
);

public sealed record TransactionInEurItem(
    decimal AmountEur,
    DateTime CreatedAtUtc,
    Guid Id
);