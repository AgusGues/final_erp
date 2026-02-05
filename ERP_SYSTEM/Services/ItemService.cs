using ERP_SYSTEM.DTOs;
using ERP_SYSTEM.Modules;
using ERP_SYSTEM.UnitOfWork;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP_SYSTEM.Services
{
    public class ItemService
    {
        private readonly ItemModule _module;
        private readonly IUnitOfWork _uow;

        // Constructor yang profesional, dependency injection lengkap
        public ItemService(ItemModule module, IUnitOfWork uow)
        {
            _module = module ?? throw new System.ArgumentNullException(nameof(module));
            _uow = uow ?? throw new System.ArgumentNullException(nameof(uow));
        }

        // Get All Items
        public Task<List<ItemDTO>> GetAllAsync(string search, int page, int pageSize, int companyId)
        {
            return Task.Run(() => _module.GetAll(search, page, pageSize, companyId));
        }

        // Get By Id (perbaikan utama)
        public Task<ItemDTO> GetByIdAsync(int id)
        {
            return Task.Run(() =>
            {
                var item = _module.GetById(id);
                if (item == null) return null;
                return item;
            });
        }

        // Create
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
                catch
                {
                    _uow.Rollback();
                    throw;
                }
            });
        }

        // Update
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
                catch
                {
                    _uow.Rollback();
                    throw;
                }
            });
        }

        // Delete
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
