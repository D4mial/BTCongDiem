namespace QuanLyUngTuyen.DAL.Entities
{
    public class SkillEntity
    {
        public int SkillNo { get; set; }
        public string SkillName { get; set; } = string.Empty;

        public ICollection<CandidateSkillEntity> CandidateSkills { get; set; } = new List<CandidateSkillEntity>();
        public ICollection<JobEntity> Jobs { get; set; } = new List<JobEntity>();
    }
}
