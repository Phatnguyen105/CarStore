namespace CarStore.Domain.Carts;

public enum CartStatus : byte
{
    Active = 0,
    Converted = 1,
    Abandoned = 2,
    Expired = 3
}
