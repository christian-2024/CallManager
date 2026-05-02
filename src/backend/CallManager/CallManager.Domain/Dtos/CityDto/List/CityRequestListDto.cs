using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.CityDto.List;

public class CityRequestListDto : BaseRequestDto
{
    public string Name { get; set; }
    public long StateId { get; set; }
}