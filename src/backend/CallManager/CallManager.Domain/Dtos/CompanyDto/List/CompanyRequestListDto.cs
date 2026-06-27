using CallManager.Domain.Enum;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.CompanyDto.List;

public class CompanyRequestListDto : BaseRequestDto
{
    public string CompanyName { get; set; }
    public long CityId { get; set; }
    public string Cnpj { get; set; }
    public string Cpf { get; set; }
    public ClientType ClientType { get; set; }
}