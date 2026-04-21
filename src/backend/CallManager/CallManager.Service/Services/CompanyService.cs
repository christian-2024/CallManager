using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;

namespace CallManager.Service.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public async Task<Company> CreateAsync(Company entity)
        {
            if (string.IsNullOrWhiteSpace(entity.CompanyName))
                throw new ArgumentException("Company name is required."); //Nome da compania é obrigatória.

            if (string.IsNullOrWhiteSpace(entity.Cnpj))
                throw new ArgumentException("Cnpj is required."); //Cnpj é obrigatório.

            if (string.IsNullOrWhiteSpace(entity.Address))
                throw new ArgumentException("Address is required."); //Endereço é obrigatório.

            if (string.IsNullOrWhiteSpace(entity.PhoneFirst))
                throw new ArgumentException("Phone is required."); //Telefone é obrigatório.

            entity.DateCreated = DateTime.UtcNow;
            entity.Situation = Domain.Enum.Situation.Active;

            await ValidateAsync(entity);

            // chama repositorio oara salvar
            return await _companyRepository.AddAsync(entity);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var task = await _companyRepository.GetByIdAsync(id);

            if (task == null) return false;

            task.Situation = Situation.Deleted;
            task.DateModified = DateTime.UtcNow;

            await _companyRepository.UpdateAsync(task);
            return true;
        }

        public async Task<IEnumerable<Company>> GetAllActiveAsync()
        {
            //Só retorna as tarefaz ativas.
            return await _companyRepository.GetAllAsync(t => t.Situation == Situation.Active);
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

            if (existingCompany.Situation == Situation.Deleted)
                throw new InvalidOperationException("Cannot update a completed company."); //Não é possível atualizar uma empresa deletada

            existingCompany.CompanyName = entity.CompanyName;
            existingCompany.Cnpj = entity.Cnpj;
            existingCompany.Address = entity.Address;
            existingCompany.PhoneFirst = entity.PhoneFirst;
            existingCompany.PhoneSecond = entity.PhoneSecond;
            existingCompany.Email = entity.Email;
            existingCompany.DateModified = DateTime.UtcNow;
            existingCompany.UserIdModified = entity.UserIdModified;

            await ValidateAsync(existingCompany);

            return await _companyRepository.UpdateAsync(existingCompany);
        }

        public async Task<bool> ValidateAsync(Company entity)
        {
            var existingCompany = await _companyRepository.GetAllAsync(t =>
                t.Cnpj == entity.Cnpj &&
                t.Id != entity.Id);

            if (existingCompany.Any())
                throw new InvalidOperationException("A company with the same CNPJ already exists."); //Já existe uma empresa com o mesmo CNPJ.

            return true;
        }
    }
}