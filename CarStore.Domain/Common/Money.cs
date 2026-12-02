namespace CarStore.Domain.Common;

public sealed class Money
{
    public decimal Amount { get; set; }
    public CurrencyCode CurrencyCode { get; set; } = CurrencyCode.VND;
}
