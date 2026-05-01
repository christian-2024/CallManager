using CallManager.Domain.Enum;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.TicketDto.List
{
    public class TicketResponseListDto : EntityBase
    {
        public string Enterprise { get; set; }

        /// <summary>
        /// Descriçao
        /// </summary>
        public string Description { get; set; }

        public string Title { get; set; }

        /// <summary>
        /// Data de conclusão
        /// </summary>
        public DateTime? DateConclusion { get; set; }

        public Status Status { get; set; }
    }
}