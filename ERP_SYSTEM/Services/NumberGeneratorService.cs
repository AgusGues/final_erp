using ERP_SYSTEM.DTOs;
using ERP_SYSTEM.Modules;
using ERP_SYSTEM.UnitOfWork;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP_SYSTEM.Services
{
    public class NumberGeneratorService
    {
        private readonly NumberSequenceModule _module;
        private readonly IUnitOfWork _uow;

        public NumberGeneratorService(NumberSequenceModule module, IUnitOfWork uow)
        {
            _module = module ?? throw new System.ArgumentNullException(nameof(module));
            _uow = uow ?? throw new System.ArgumentNullException(nameof(_uow));
        }

        public async Task<string> GenerateAsync(int companyId, string entityName)
        {
            return await Task.Run(() =>
            {
                _uow.BeginTransaction();

                try
                {
                    var seq = _module.Get(companyId, entityName);

                    if (seq == null)
                        throw new Exception($"Number sequence {entityName} not found");

                    int newNumber = seq.LastNumber + 1;

                    _module.UpdateLastNumber(seq.SequenceId, newNumber, _uow.Transaction);

                    _uow.Commit();

                    string numberPart = newNumber.ToString().PadLeft(seq.NumberLength, '0');

                    return $"{seq.Prefix}-{numberPart}";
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
