namespace CallManager.Domain.Enum
{
    public enum Status : byte
    {
        Pending = 1,
        InProgress,
        Completed,
        Canceled
    }
}