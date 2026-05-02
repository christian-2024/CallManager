using AutoMapper;
using CallManager.Domain.Dtos.CityDto;
using CallManager.Domain.Dtos.CityDto.List;
using CallManager.Domain.Dtos.CompanyDto;
using CallManager.Domain.Dtos.CompanyDto.List;
using CallManager.Domain.Dtos.StateDto;
using CallManager.Domain.Dtos.StateDto.List;
using CallManager.Domain.Dtos.TicketDto;
using CallManager.Domain.Dtos.TicketDto.List;
using CallManager.Domain.Dtos.UserDto;
using CallManager.Domain.Dtos.UserDto.List;
using CallManager.Domain.Entities;

namespace CallManager.CrossCutting.DependencyInjection.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Add your mapping configurations here
        // For example:
        // CreateMap<SourceClass, DestinationClass>();

        #region Ticket

        CreateMap<Ticket, TicketResponseListDto>();
        CreateMap<Ticket, TicketResponseDto>().ReverseMap();
        CreateMap<Ticket, TicketRequestListDto>().ReverseMap();
        CreateMap<Ticket, TicketRequestInsertDto>().ReverseMap();
        CreateMap<Ticket, TicketRequestUpdateDto>().ReverseMap();

        #endregion Ticket

        #region City

        CreateMap<City, CityResponseListDto>();
        CreateMap<City, CityDto>().ReverseMap();
        CreateMap<City, CityResponseDto>().ReverseMap();
        CreateMap<City, CityRequestListDto>().ReverseMap();
        CreateMap<City, CityRequestInsertDto>().ReverseMap();
        CreateMap<City, CityRequestUpdateDto>().ReverseMap();

        #endregion City

        #region User

        CreateMap<User, UserResponseListDto>();
        CreateMap<User, UserResponseDto>().ReverseMap();
        CreateMap<User, UserRequestListDto>().ReverseMap();
        CreateMap<User, UserRequestInsertDto>().ReverseMap();
        CreateMap<User, UserRequestUpdateDto>().ReverseMap();

        #endregion User

        #region State

        CreateMap<State, StateOfCitiesDto>().ReverseMap();
        CreateMap<State, StateResponseListDto>();
        CreateMap<State, StateResponseDto>().ReverseMap();
        CreateMap<State, StateRequestListDto>().ReverseMap();
        CreateMap<State, StateRequestInsertDto>().ReverseMap();
        CreateMap<State, StateRequestUpdateDto>().ReverseMap();

        #endregion State

        #region Company

        CreateMap<Company, CompanyResponseListDto>();
        CreateMap<Company, CompanyResponseDto>().ReverseMap();
        CreateMap<Company, CompanyRequestListDto>().ReverseMap();
        CreateMap<Company, CompanyRequestInsertDto>().ReverseMap();
        CreateMap<Company, CompanyRequestUpdateDto>().ReverseMap();

        #endregion Company
    }
}