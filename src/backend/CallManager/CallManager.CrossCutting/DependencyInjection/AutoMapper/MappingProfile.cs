using AutoMapper;
using CallManager.Domain.Entities;
using CallManager.Domain.Dtos.TicketDto.List;
using CallManager.Domain.Dtos.TicketDto;

namespace CallManager.CrossCutting.DependencyInjection.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Add your mapping configurations here
            // For example:
            // CreateMap<SourceClass, DestinationClass>();

            CreateMap<Ticket, TicketResponseListDto>();
            CreateMap<Ticket, TicketResponseDto>().ReverseMap();
            CreateMap<Ticket, TicketRequestListDto>().ReverseMap();
            CreateMap<Ticket, TicketRequestInsertDto>().ReverseMap();
            CreateMap<Ticket, TicketRequestUpdateDto>().ReverseMap();
        }
    }
}