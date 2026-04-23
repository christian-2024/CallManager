using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Entities
{
    public class State : EntityBase
    {
        public string Name { get; set; }
        public string Uf { get; set; }

        /// <summary>
        /// Código do IBGE
        /// </summary>
        public string StateCode { get; set; }

        public virtual ICollection<City> Citys { get; set; }
    }
}