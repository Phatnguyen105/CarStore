namespace CarStore.Domain.Common;

public sealed class Money
{
    public decimal Amount { get; init; }
    public CurrencyCode CurrencyCode { get; init; } = CurrencyCode.VND;
}
