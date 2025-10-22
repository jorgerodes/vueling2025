namespace GNB.Application.Transactions;

public sealed record TransactionDto(string Sku, decimal Amount, string Currency);