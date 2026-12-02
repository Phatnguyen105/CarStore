namespace CarStore.Application.Models.Orders.Requests;

public sealed class ChangeFulfillmentStatusRequest
{
    public FulfillmentStatus Status { get; init; }
    public byte[] RowVersion { get; init; } = [];
}
