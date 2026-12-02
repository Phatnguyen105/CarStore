namespace CarStore.Domain.Media.Enums;

public enum MediaStatus : byte
{
    Uploading = 0,
    Processing = 1,
    Ready = 2,
    Failed = 3,
    Deleted = 4
}
