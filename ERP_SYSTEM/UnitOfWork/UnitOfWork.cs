using System.Data;
using Microsoft.Data.SqlClient;

namespace ERP_SYSTEM.UnitOfWork
{
    public interface IUnitOfWork
    {
        IDbTransaction Transaction { get; }
        void BeginTransaction();
        void Commit();
        void Rollback();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly IDbConnection _conn;
        private IDbTransaction _transaction;

        public UnitOfWork(IDbConnection conn) => _conn = conn;

        public IDbTransaction Transaction => _transaction;

        public void BeginTransaction() => _transaction = _conn.BeginTransaction();
        public void Commit() 
        { 
            _transaction?.Commit(); _transaction = null; 
        }
        public void Rollback() 
        { 
            _transaction?.Rollback(); _transaction = null; 
        }
    }


}
