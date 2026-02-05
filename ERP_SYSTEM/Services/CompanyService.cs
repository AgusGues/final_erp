using ERP_SYSTEM.DTOs;
using ERP_SYSTEM.Modules;
using ERP_SYSTEM.UnitOfWork;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP_SYSTEM.Services
{
    public class CompanyService
    {
        private readonly CompanyModule _module;
        private readonly IUnitOfWork _uow;

        public CompanyService(CompanyModule module, IUnitOfWork uow)
        {
            _module = module?? throw new System.ArgumentNullException(nameof(module));
            _uow = uow?? throw new System.ArgumentNullException(nameof(_uow));
        }

        //Get All Company
        public Task<List<CompanyDTO>> GetAllAsync(string search, int page, int pageSize, int companyId)
        {
            return Task.Run(() => _module.GetAll(search, page, pageSize, companyId));
        }

        //Get By Id
        public Task<CompanyDTO> GetByIdAsync(int id)
        {
            return Task.Run(() => 
            {
                var company = _module.GetById(id);
                if (company == null) return null;
                return company;
            });
        }

        //Create Company
        public async Task CreateAsync(CompanyDTO company)
        {
            await Task.Run(() =>
            {
                _uow.BeginTransaction();
                try
                {
                    _module.Insert(company, _uow.Transaction);
                    _uow.Commit();
                }
                catch
                {
                    _uow.Rollback();
                    throw;
                }
            });
        }

        //Update Company
        public async Task UpdateAsync(CompanyDTO company)
        {
            await Task.Run(() =>
            {
                _uow.BeginTransaction();
                try
                {
                    _module.Update(company, _uow.Transaction);
                    _uow.Commit();
                }
                catch 
                {
                    _uow.Rollback();
                    throw;
                }
            });
        }

        //Delete Company
        public async Task DeleteAsync(int id)
        {
            await Task.Run(() =>
            {
                _uow.BeginTransaction();
                try
                {
                    _module.Delete(id, _uow.Transaction);
                    _uow.Commit();
                }
                catch
                {
                    _uow.Rollback();
                    throw;
                }
            });
        }
    }
}
