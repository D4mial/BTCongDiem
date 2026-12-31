namespace QuanLyUngTuyen.DAL.Entities
{
    public class CandidateSkillEntity
    {
        public int CVNo { get; set; }
        public int SkillNo { get; set; }

        public CandidateEntity Candidate { get; set; } = null!;
        public SkillEntity Skill { get; set; } = null!;
    }
}
