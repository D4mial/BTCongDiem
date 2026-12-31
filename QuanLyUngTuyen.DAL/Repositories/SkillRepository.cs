using Microsoft.Data.SqlClient;
using QuanLyUngTuyen.DAL.Repositories.Interfaces;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.DAL.Repositories
{
    public class SkillRepository : RepositoryBase, ISkillRepository
    {
        public SkillRepository(SqlConnection connection, Func<SqlTransaction?> transactionProvider)
            : base(connection, transactionProvider)
        {
        }

        public List<Skill> GetAll()
        {
            var skills = new List<Skill>();
            const string sql = "SELECT SkillNo, SkillName FROM dbo.Skill ORDER BY SkillNo ASC;";

            using SqlCommand cmd = CreateCommand(sql);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                skills.Add(new Skill
                {
                    SkillNo = reader.GetInt32(0),
                    SkillName = reader.GetString(1)
                });
            }

            return skills;
        }
    }
}
