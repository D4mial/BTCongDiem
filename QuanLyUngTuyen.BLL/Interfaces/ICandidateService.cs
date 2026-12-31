using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.BLL.Interfaces
{
    public interface ICandidateService
    {
        List<Candidate> GetAllCandidates();
        Candidate? GetByEmail(string email);
        HashSet<int> GetSkillIdsByCandidate(int cvNo);
        int AddCandidate(Candidate candidate, IEnumerable<int> skillIds);
        void UpdateCandidate(Candidate candidate, IEnumerable<int> skillIds);
        void DeleteCandidate(int cvNo);
    }
}
