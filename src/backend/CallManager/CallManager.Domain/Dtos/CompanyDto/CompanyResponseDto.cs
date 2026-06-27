using CallManager.Domain.Enum;

namespace CallManager.Domain.Dtos.CompanyDto;

public class CompanyResponseDto
{
    public long Id { get; set; }
    public string CompanyName { get; set; }
    public string SocialReason { get; set; }
    public string Address { get; set; }
    public string Number { get; set; }
    public string Complement { get; set; }
    public string Cpf { get; set; }
    public string Cnpj { get; set; }
    public string StateRegistration { get; set; }
    public string Neighborhood { get; set; }
    public string ZipCode { get; set; }
    public string PhoneFirst { get; set; }
    public string PhoneSecond { get; set; }
    public string Email { get; set; }
    

    //relacionamento
    public long CityId { get; set; }
    public ClientType ClientType { get; set; }
}