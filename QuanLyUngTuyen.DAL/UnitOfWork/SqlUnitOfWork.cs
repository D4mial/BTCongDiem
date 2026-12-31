using Microsoft.Data.SqlClient;
using QuanLyUngTuyen.DAL.Repositories;
using QuanLyUngTuyen.DAL.Repositories.Interfaces;

namespace QuanLyUngTuyen.DAL.UnitOfWork
{
    public class SqlUnitOfWork : IUnitOfWork
    {
        private readonly SqlConnection _connection;
        private SqlTransaction? _transaction;
        private ICandidateRepository? _candidates;
        private ISkillRepository? _skills;
        private IJobRepository? _jobs;
        private bool _disposed;

        public SqlUnitOfWork(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Chuỗi kết nối không được để trống.", nameof(connectionString));
            }

            _connection = new SqlConnection(connectionString);
            _connection.Open();
        }

        public ICandidateRepository Candidates =>
            _candidates ??= new CandidateRepository(_connection, () => _transaction);

        public ISkillRepository Skills =>
            _skills ??= new SkillRepository(_connection, () => _transaction);

        public IJobRepository Jobs =>
            _jobs ??= new JobRepository(_connection, () => _transaction);

        public void BeginTransaction()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_transaction != null)
            {
                throw new InvalidOperationException("Transaction đã được bắt đầu.");
            }

            _transaction = _connection.BeginTransaction();
        }

        public void Commit()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_transaction == null)
            {
                throw new InvalidOperationException("Chưa có transaction nào đang hoạt động để Commit.");
            }

            try
            {
                _transaction.Commit();
            }
            finally
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }

        public void Rollback()
        {
            if (_disposed || _transaction == null)
            {
                return;
            }

            try
            {
                _transaction.Rollback();
            }
            finally
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            if (_transaction != null)
            {
                try
                {
                    _transaction.Rollback();
                }
                catch
                {
                    // Ignore rollback errors during disposal if connection/transaction already failed.
                }
                finally
                {
                    _transaction.Dispose();
                    _transaction = null;
                }
            }

            _connection.Dispose();
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
