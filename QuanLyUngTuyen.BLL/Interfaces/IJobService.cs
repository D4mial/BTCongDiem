using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.BLL.Interfaces
{
    public interface IJobService
    {
        List<Job> GetAllJobs();
        List<Candidate> GetMatchingCandidates(Job job);
    }
}
