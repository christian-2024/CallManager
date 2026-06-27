using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Entities
{
    public class Company : EntityBase
    {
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

        //Relacionamento
        public long CityId { get; set; }

        public virtual City City { get; set; }
        public ClientType ClientType { get; set; }
    }
}