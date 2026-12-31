namespace QuanLyUngTuyen.DTO
{
    public class Skill
    {
        public int SkillNo { get; set; }
        public string SkillName { get; set; } = string.Empty;

        public override string ToString() => SkillName;
    }
}
