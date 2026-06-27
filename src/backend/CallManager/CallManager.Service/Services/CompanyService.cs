using AutoMapper;
using CallManager.Domain.Dtos.CompanyDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace CallManager.Service.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IValidator<Company> _validator;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository companyRepository, IValidator<Company> validator, IMapper mapper)
        {
            _companyRepository = companyRepository ?? throw new ArgumentNullException(nameof(companyRepository));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _mapper = mapper;
        }

        public async Task<Company> CreateAsync(Company entity)
        {
            if (string.IsNullOrWhiteSpace(entity.CompanyName))
                throw new ArgumentException("Company name is required."); //Nome da compania é obrigatória.

            if (string.IsNullOrWhiteSpace(entity.Address))
                throw new ArgumentException("Address is required."); //Endereço é obrigatório.

            if (entity.ClientType == ClientType.PhysicalPerson) // Pessoa Física
            {
                if (string.IsNullOrWhiteSpace(entity.Cpf))
                    throw new ArgumentException("Cpf is required."); //Cpf é obrigatório.
            }
            else if (entity.ClientType == ClientType.LegalPerson) // Pessoa Jurídica

            {
                if (string.IsNullOrWhiteSpace(entity.Cnpj))
                    throw new ArgumentException("Cnpj is required."); //Cnpj é obrigatório.
            }

            entity.DateCreated = DateTime.Now;
            entity.Situation = Domain.Enum.Situation.Active;

            var validationResult = await Validate(entity);
            if (validationResult.Any())
                throw new InvalidOperationException(string.Join("; ", validationResult.Select(v => v.ErrorMessage)));

            // chama repositorio para salvar
            return await _companyRepository.AddAsync(entity);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var task = await _companyRepository.GetByIdAsync(id);

            if (task == null) return false;

            task.Situation = Situation.Deleted;
            task.DateModified = DateTime.Now;

            await _companyRepository.UpdateAsync(task);
            return true;
        }

        public async Task<IEnumerable<Company>> GetAllAsync(Expression<Func<Company, bool>> predicate)
        {
            var result = await _companyRepository.GetAllAsync(predicate);
            return result;
        }

        public async Task<PagedListDto<CompanyResponseListDto>> GetAllCompany(CompanyRequestListDto companyRequestListDto)
        {
            _ = _companyRepository ?? throw new ArgumentNullException(nameof(companyRequestListDto));

            var result = await _companyRepository.GetAllCompanyFilter(companyRequestListDto);

            IEnumerable<CompanyResponseListDto> CompanyDto = _mapper.Map<IEnumerable<Company>, IEnumerable<CompanyResponseListDto>>(result);

            return new PagedListDto<CompanyResponseListDto>(CompanyDto, companyRequestListDto.PageNumber, companyRequestListDto.PageSize, result.TotalCount);
        }

        public async Task<Company> GetAsync(Expression<Func<Company, bool>> predicate)
        {
            var result = await _companyRepository.GetAsync(predicate);
            return result;
        }

        public async Task<Company> GetByIdAsync(long id)
        {
            return await _companyRepository.GetByIdAsync(id);
        }

        public async Task<Company> UpdateAsync(Company entity)
        {
            var existingCompany = await _companyRepository.GetByIdAsync(entity.Id);

            if (existingCompany == null)
                throw new KeyNotFoundException("Company not found."); //Empresa não encontrada.

            existingCompany.CompanyName = entity.CompanyName;
            existingCompany.SocialReason = entity.SocialReason;
            existingCompany.Cnpj = entity.Cnpj;
            existingCompany.Address = entity.Address;
            existingCompany.PhoneFirst = entity.PhoneFirst;
            existingCompany.PhoneSecond = entity.PhoneSecond;
            existingCompany.Email = entity.Email;
            existingCompany.DateModified = DateTime.Now;
            existingCompany.UserIdModified = entity.UserIdModified;

            return await _companyRepository.UpdateAsync(existingCompany);
        }

        public async Task<List<ValidationFailure>> Validate(Company entity)
        {
            _ = entity ?? throw new ArgumentNullException(nameof(entity));

            var errors = new List<ValidationFailure>();
            var validacao = _validator.Validate(entity);

            if (!validacao.IsValid)
                errors.AddRange(validacao.Errors);

            var validation = await GetAsync(c => c.Situation == Situation.Active && c.CompanyName.ToLower().Equals(entity.CompanyName.ToLower()));
            if (validation is { } && validation.Id > 0)
                errors.Add(new ValidationFailure("City", "Já existe um registro igual a esse."));

            return errors;
        }
    }
}