using Microsoft.EntityFrameworkCore.Storage;
using QuanLyUngTuyen.DAL.Context;
using QuanLyUngTuyen.DAL.Repositories;
using QuanLyUngTuyen.DAL.Repositories.Interfaces;

namespace QuanLyUngTuyen.DAL.UnitOfWork
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly CandidatesDbContext _context;
        private IDbContextTransaction? _transaction;
        private ICandidateRepository? _candidates;
        private ISkillRepository? _skills;
        private IJobRepository? _jobs;
        private bool _disposed;

        public EfUnitOfWork(CandidatesDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public ICandidateRepository Candidates =>
            _candidates ??= new CandidateRepository(_context);

        public ISkillRepository Skills =>
            _skills ??= new SkillRepository(_context);

        public IJobRepository Jobs =>
            _jobs ??= new JobRepository(_context);

        public int SaveChanges()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _context.SaveChanges();
        }

        public void BeginTransaction()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_transaction != null)
            {
                throw new InvalidOperationException("Transaction đã được bắt đầu.");
            }

            _transaction = _context.Database.BeginTransaction();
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

            _context.Dispose();
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
