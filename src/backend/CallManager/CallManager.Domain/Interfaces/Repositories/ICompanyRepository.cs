using CallManager.Domain.Dtos.CompanyDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Interfaces.Repositories;

public interface ICompanyRepository : IRepositoryBase<Company>
{
    Task<PagedListDto<Company>> GetAllCompanyFilter(CompanyRequestListDto requestDto);
}