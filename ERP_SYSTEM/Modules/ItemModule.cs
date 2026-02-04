using System.Collections.Generic;
using System.Data;
using ERP_SYSTEM.Repositories;
using ERP_SYSTEM.DTOs;

namespace ERP_SYSTEM.Modules
{
    public class ItemModule
    {
        private readonly GenericRepository _repo;
        public ItemModule(GenericRepository repo) => _repo = repo;

        public List<ItemDTO> GetAll(string search, int page, int pageSize, int companyId)
        {
            var query = @"SELECT * FROM Items 
                      WHERE (@CompanyId = 0 OR CompanyId = @CompanyId) 
                        AND (ItemName LIKE @Search OR ItemCode LIKE @Search)
                      ORDER BY ItemId
                      OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var parameters = new
            {
                CompanyId = companyId,
                Search = $"%{search}%",
                Offset = (page - 1) * pageSize,
                PageSize = pageSize
            };

            return _repo.Query<ItemDTO>(query, parameters);
        }

        public void Insert(ItemDTO item, IDbTransaction transaction)
        {
            var query = @"INSERT INTO Items(ItemCode, ItemName, BaseUnitId, ItemType) 
                      VALUES(@ItemCode, @ItemName, @BaseUnitId, @ItemType)";
            _repo.Execute(query, item, transaction);
        }

        public void Update(ItemDTO item, IDbTransaction transaction)
        {
            var query = @"UPDATE Items 
                      SET ItemCode=@ItemCode, ItemName=@ItemName, BaseUnitId=@BaseUnitId, ItemType=@ItemType
                      WHERE ItemId=@ItemId";
            _repo.Execute(query, item, transaction);
        }

        public void Delete(int itemId, IDbTransaction transaction)
        {
            var query = @"DELETE FROM Items WHERE ItemId=@ItemId";
            _repo.Execute(query, new { ItemId = itemId }, transaction);
        }
    }
}
