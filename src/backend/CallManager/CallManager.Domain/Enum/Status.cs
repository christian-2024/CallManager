namespace CallManager.Domain.Enum
{
    public enum Status : byte
    {
        Open = 1,
        CompletedByTechnician,
        CompletedBySupervisor,
        Canceled
    }
}