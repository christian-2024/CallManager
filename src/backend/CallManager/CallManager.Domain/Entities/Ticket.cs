using CallManager.Domain.Enum;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Entities
{
    public class Ticket : EntityBase
    {
        ///<summary>
        /// Empresa
        ///</summary>
        public string Enterprise { get; set; } = string.Empty;

        public string Title { get; set; }

        /// <summary>
        /// Descriçao
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Data de conclusão
        /// </summary>
        public DateTime? DateConclusion { get; set; }

        public Status Status { get; set; } = Status.Open;
    }
}