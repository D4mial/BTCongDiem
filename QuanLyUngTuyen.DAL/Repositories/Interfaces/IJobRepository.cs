using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.DAL.Repositories.Interfaces
{
    public interface IJobRepository
    {
        List<Job> GetAll();
        List<Candidate> GetMatchingCandidates(Job job);
    }
}
