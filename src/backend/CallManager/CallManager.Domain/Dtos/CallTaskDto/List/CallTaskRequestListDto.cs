using CallManager.Domain.Enum;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.CallTaskDto.List
{
    public class CallTaskRequestListDto : BaseRequestDto
    {
        public string Enterprise { get; set; }
        public Status Status { get; set; }
    }
}