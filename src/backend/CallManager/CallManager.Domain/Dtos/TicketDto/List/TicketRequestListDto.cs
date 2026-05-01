using CallManager.Domain.Enum;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.TicketDto.List
{
    public class TicketRequestListDto : BaseRequestDto
    {
        public string Enterprise { get; set; }
        public string Title { get; set; }
        public Status Status { get; set; }
    }
}