using ERP_SYSTEM.DTOs;
using ERP_SYSTEM.Repositories;
using System.Data;

namespace ERP_SYSTEM.Modules
{
    public class NumberSequenceModule
    {
        private readonly GenericRepository _repo;
        public NumberSequenceModule(GenericRepository repo) => _repo = repo;

        public NumberSequenceDTO Get(int companyId, string entityName)
        {
            var query = @"SELECT *
                          FROM NumberSequence
                          WHERE CompanyId = @CompanyId
                          AND EntityName = @EntityName
                          AND IsActive = 1";

            return _repo.QuerySingle<NumberSequenceDTO>(query, new
            {
                CompanyId = companyId,
                EntityName = entityName
            });
        }

        public void UpdateLastNumber(int sequenceId, int lastNumber, IDbTransaction transaction)
        {
            var query = @"
                        UPDATE NumberSequence SET 
                        LastNumber = @LastNumber
                        WHERE SequenceId = @SequenceId";

            _repo.Execute(query, new
            {
                SequenceId = sequenceId,
                LastNumber = lastNumber
            }, transaction);
        }
    }
}
