using ERP_SYSTEM.DTOs;
using ERP_SYSTEM.Repositories;
using System.Collections.Generic;
using System.Data;

namespace ERP_SYSTEM.Modules
{
    public class CompanyModule
    {
        private readonly GenericRepository _repo;
        public CompanyModule(GenericRepository repo) => _repo = repo;

        public List<CompanyDTO> GetAll(string search, int page, int pageSize, int companyId)
        {
            var query = @"
                         
                        ";
            var param = new
            {
                CompanyId = companyId,
                Search = $"%{search}%",
                Offset = (page - 1) * pageSize,
                pageSize = pageSize
            };

            return _repo.Query<CompanyDTO>(query, param);
        }

        public CompanyDTO GetById(int id) 
        {
            var query = @"select * from Company where CompanyId = @Id";
            return _repo.Query<CompanyDTO>(query,new{CompanyId = id}).FirstOrDefault();
        }

        public void Insert(CompanyDTO company, IDbTransaction transaction)
        {
            var query = @"Insert into Company(
                                              CompanyId,
                                              CompanyCode,
                                              CompanyName,
                                              BaseCurrencyCode
                                              )
                                              VALUES
                                              (
                                              @CompanyId,
                                              @CompanyCode,
                                              @CompanyName,
                                              @BaseCurrencyCode
                                              )";
            _repo.Execute(query,company,transaction);
        }

        public void Update(CompanyDTO company, IDbTransaction transaction)
        {
            var query = @"
                        Update Company set CompanyName = @CompanyName, 
                        BaseCurrencyCode=@BaseCurrencyCode
                        where CompanyId = @CompanyId";
            _repo.Execute(query,company,transaction);
        }

        public void Delete(int companyId, IDbTransaction transaction)
        {
            var query = @"Delete from Company where CompanyId = @CompanyId";
            _repo.Execute(query, new { CompanyId = companyId }, transaction);
        }
    }
}
