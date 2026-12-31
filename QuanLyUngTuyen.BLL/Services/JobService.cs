using QuanLyUngTuyen.BLL.Interfaces;
using QuanLyUngTuyen.DAL.UnitOfWork;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.BLL.Services
{
    public class JobService : IJobService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;

        public JobService() : this(new SqlUnitOfWorkFactory())
        {
        }

        public JobService(IUnitOfWorkFactory unitOfWorkFactory)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
        }

        public List<Job> GetAllJobs()
        {
            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            return uow.Jobs.GetAll();
        }

        public List<Candidate> GetMatchingCandidates(Job job)
        {
            if (job == null)
            {
                throw new ArgumentNullException(nameof(job));
            }

            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            return uow.Jobs.GetMatchingCandidates(job);
        }
    }
}
