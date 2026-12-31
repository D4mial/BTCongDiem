using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.DAL.Repositories.Interfaces
{
    public interface ICandidateRepository
    {
        List<Candidate> GetAll();
        Candidate? GetById(int cvNo);
        Candidate? GetByEmail(string email);
        HashSet<int> GetSkillIds(int cvNo);
        int Insert(Candidate candidate);
        void Update(Candidate candidate);
        void Delete(int cvNo);
        void ReplaceSkills(int cvNo, IEnumerable<int> skillIds);
        void DeleteSkills(int cvNo);
    }
}
