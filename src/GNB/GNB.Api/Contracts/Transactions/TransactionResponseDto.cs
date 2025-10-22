namespace GNB.Api.Contracts;

public sealed record TransactionResponseDto(
    string Sku,
    decimal Amount,
    string Currency,
    DateTime CreatedAtUtc,
    Guid Id
);