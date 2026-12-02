namespace CarStore.Application.Models.Orders.Requests;

public sealed class ChangePaymentStatusRequest
{
    public PaymentStatus Status { get; init; }
    public byte[] RowVersion { get; init; } = [];
}
