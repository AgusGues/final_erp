using System.Threading.Tasks;
using System.Collections.Generic;
using ERP_SYSTEM.DTOs;
using System.Reflection;
using ERP_SYSTEM.Modules;
using ERP_SYSTEM.UnitOfWork;

namespace ERP_SYSTEM.Services
{
    public class ItemService
    {
        private readonly ItemModule _module;
        private readonly IUnitOfWork _uow;
        public async Task CreateAsync(ItemDTO item)
        {
            await Task.Run(() =>
            {
                _uow.BeginTransaction();
                try
                {
                    _module.Insert(item, _uow.Transaction);
                    _uow.Commit();
                }
                catch { _uow.Rollback(); throw; }
            });
        }

        public async Task UpdateAsync(ItemDTO item)
        {
            await Task.Run(() =>
            {
                _uow.BeginTransaction();
                try
                {
                    _module.Update(item, _uow.Transaction);
                    _uow.Commit();
                }
                catch { _uow.Rollback(); throw; }
            });
        }

        public async Task DeleteAsync(int itemId)
        {
            await Task.Run(() =>
            {
                _uow.BeginTransaction();
                try
                {
                    _module.Delete(itemId, _uow.Transaction);
                    _uow.Commit();
                }
                catch { _uow.Rollback(); throw; }
            });
        }
    }
}
