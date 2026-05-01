using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.CompanyDto.List;

public class CompanyResponseListDto : EntityBase
{
    public long Id { get; set; }
    public string CompanyName { get; set; }
    public string SocialReason { get; set; }
    public string Cnpj { get; set; }
    public string PhoneFirst { get; set; }
    public CityDto.CityDto City { get; set; }
    public List<string>? Errors { get; set; } = new List<string>();
}