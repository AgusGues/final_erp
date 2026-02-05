using System.Data;
using Dapper;
using System.Collections.Generic;

namespace ERP_SYSTEM.Repositories
{
    public class GenericRepository
    {
        private readonly IDbConnection _conn;

        public GenericRepository(IDbConnection conn) => _conn = conn;

        public List<T> Query<T>(string sql, object param = null)
        {
            return _conn.Query<T>(sql, param).AsList();
        }

        public int Execute(string sql, object param = null, IDbTransaction transaction = null)
        {
            return _conn.Execute(sql, param, transaction);
        }

        public T QuerySingle<T>(string sql, object param = null)
        {
            return _conn.QuerySingleOrDefault<T>(sql, param);
        }

    }
}
