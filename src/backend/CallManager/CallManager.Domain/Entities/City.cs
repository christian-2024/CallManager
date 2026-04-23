using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Entities
{
    public class City : EntityBase
    {
        public string Name { get; set; }

        /// <summary>
        /// Código do IBGE
        /// </summary>
        public string CityCode { get; set; } = string.Empty;

        //Relacionamento
        public long StateId { get; set; }

        public virtual State State { get; set; }

        public virtual ICollection<Company> Companies { get; set; }
    }
}