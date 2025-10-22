namespace GNB.Api.Contracts.Rates;

/// <summary>
/// Public API contract for rates. Exposes factor as decimal (e.g., 0.89, 1.12).
/// </summary>
public sealed record RateResponseDto(string From, string To, decimal Rate);
