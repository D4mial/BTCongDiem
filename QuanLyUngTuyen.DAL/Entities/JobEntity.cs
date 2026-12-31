namespace QuanLyUngTuyen.DAL.Entities
{
    public class JobEntity
    {
        public int JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string? JobDescription { get; set; }
        public int RequiredSkillId { get; set; }
        public int RequiredExperience { get; set; }
        public decimal RequiredMaxSalary { get; set; }

        public SkillEntity RequiredSkill { get; set; } = null!;
    }
}
