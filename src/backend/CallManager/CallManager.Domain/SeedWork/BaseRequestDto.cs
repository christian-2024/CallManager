using CallManager.Domain.Enum;

namespace CallManager.Domain.SeedWork
{
    public class BaseRequestDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public Situation Situation { get; set; } = Situation.Active;
    }
}