using CallManager.Domain.Dtos.CompanyDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;
using FluentValidation.Results;

namespace CallManager.Domain.Interfaces.Services;

public interface ICompanyService : IServiceBase<Company>
{
    Task<List<ValidationFailure>> Validate(Company entity);

    Task<PagedListDto<CompanyResponseListDto>> GetAllCompany(CompanyRequestListDto requestListDto);
}