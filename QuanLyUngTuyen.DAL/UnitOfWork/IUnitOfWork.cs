using QuanLyUngTuyen.DAL.Repositories.Interfaces;

namespace QuanLyUngTuyen.DAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        ICandidateRepository Candidates { get; }
        ISkillRepository Skills { get; }
        IJobRepository Jobs { get; }

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
