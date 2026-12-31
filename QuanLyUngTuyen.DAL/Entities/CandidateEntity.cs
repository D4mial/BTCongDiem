namespace QuanLyUngTuyen.DAL.Entities
{
    public class CandidateEntity
    {
        public int CVNo { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public int? WorkExperienceYear { get; set; }
        public decimal? ExpectedSalary { get; set; }

        public ICollection<CandidateSkillEntity> CandidateSkills { get; set; } = new List<CandidateSkillEntity>();
    }
}
