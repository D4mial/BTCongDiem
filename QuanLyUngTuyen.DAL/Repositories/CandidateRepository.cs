using Microsoft.Data.SqlClient;
using QuanLyUngTuyen.DAL.Repositories.Interfaces;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.DAL.Repositories
{
    public class CandidateRepository : RepositoryBase, ICandidateRepository
    {
        public CandidateRepository(SqlConnection connection, Func<SqlTransaction?> transactionProvider)
            : base(connection, transactionProvider)
        {
        }

        public List<Candidate> GetAll()
        {
            var candidates = new List<Candidate>();
            const string sql = @"
                SELECT CVNo, FullName, EmailAddress, WorkExperienceYear, ExpectedSalary
                FROM dbo.Candidate
                ORDER BY CVNo ASC;";

            using SqlCommand cmd = CreateCommand(sql);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                candidates.Add(MapCandidate(reader));
            }

            return candidates;
        }

        public Candidate? GetById(int cvNo)
        {
            const string sql = @"
                SELECT CVNo, FullName, EmailAddress, WorkExperienceYear, ExpectedSalary
                FROM dbo.Candidate
                WHERE CVNo = @CVNo;";

            using SqlCommand cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@CVNo", cvNo);

            using SqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? MapCandidate(reader) : null;
        }

        public Candidate? GetByEmail(string email)
        {
            const string sql = @"
                SELECT CVNo, FullName, EmailAddress, WorkExperienceYear, ExpectedSalary
                FROM dbo.Candidate
                WHERE EmailAddress = @EmailAddress;";

            using SqlCommand cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@EmailAddress", email.Trim());

            using SqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? MapCandidate(reader) : null;
        }

        public HashSet<int> GetSkillIds(int cvNo)
        {
            var skillIds = new HashSet<int>();
            const string sql = "SELECT SkillNo FROM dbo.CandidateSkill WHERE CVNo = @CVNo;";

            using SqlCommand cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@CVNo", cvNo);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                skillIds.Add(reader.GetInt32(0));
            }

            return skillIds;
        }

        public int Insert(Candidate candidate)
        {
            const string sql = @"
                INSERT INTO dbo.Candidate (FullName, EmailAddress, WorkExperienceYear, ExpectedSalary)
                OUTPUT INSERTED.CVNo
                VALUES (@FullName, @EmailAddress, @WorkExperienceYear, @ExpectedSalary);";

            using SqlCommand cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@FullName", candidate.FullName.Trim());
            cmd.Parameters.AddWithValue("@EmailAddress", candidate.EmailAddress.Trim());
            cmd.Parameters.AddWithValue("@WorkExperienceYear",
                candidate.WorkExperienceYear.HasValue ? candidate.WorkExperienceYear.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ExpectedSalary",
                candidate.ExpectedSalary.HasValue ? candidate.ExpectedSalary.Value : DBNull.Value);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Candidate candidate)
        {
            const string sql = @"
                UPDATE dbo.Candidate
                SET FullName = @FullName,
                    EmailAddress = @EmailAddress,
                    WorkExperienceYear = @WorkExperienceYear,
                    ExpectedSalary = @ExpectedSalary
                WHERE CVNo = @CVNo;";

            using SqlCommand cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@CVNo", candidate.CVNo);
            cmd.Parameters.AddWithValue("@FullName", candidate.FullName.Trim());
            cmd.Parameters.AddWithValue("@EmailAddress", candidate.EmailAddress.Trim());
            cmd.Parameters.AddWithValue("@WorkExperienceYear",
                candidate.WorkExperienceYear.HasValue ? candidate.WorkExperienceYear.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ExpectedSalary",
                candidate.ExpectedSalary.HasValue ? candidate.ExpectedSalary.Value : DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int cvNo)
        {
            const string sql = "DELETE FROM dbo.Candidate WHERE CVNo = @CVNo;";
            using SqlCommand cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@CVNo", cvNo);
            cmd.ExecuteNonQuery();
        }

        public void ReplaceSkills(int cvNo, IEnumerable<int> skillIds)
        {
            DeleteSkills(cvNo);

            const string insertSql = @"
                INSERT INTO dbo.CandidateSkill (CVNo, SkillNo)
                VALUES (@CVNo, @SkillNo);";

            foreach (int skillId in skillIds.Distinct())
            {
                using SqlCommand cmd = CreateCommand(insertSql);
                cmd.Parameters.AddWithValue("@CVNo", cvNo);
                cmd.Parameters.AddWithValue("@SkillNo", skillId);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteSkills(int cvNo)
        {
            const string sql = "DELETE FROM dbo.CandidateSkill WHERE CVNo = @CVNo;";
            using SqlCommand cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@CVNo", cvNo);
            cmd.ExecuteNonQuery();
        }

        private static Candidate MapCandidate(SqlDataReader reader)
        {
            return new Candidate
            {
                CVNo = reader.GetInt32(0),
                FullName = reader.GetString(1),
                EmailAddress = reader.GetString(2),
                WorkExperienceYear = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                ExpectedSalary = reader.IsDBNull(4) ? null : reader.GetDecimal(4)
            };
        }
    }
}
