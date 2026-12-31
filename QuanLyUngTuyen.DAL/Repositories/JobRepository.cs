using Microsoft.Data.SqlClient;
using QuanLyUngTuyen.DAL.Repositories.Interfaces;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.DAL.Repositories
{
    public class JobRepository : RepositoryBase, IJobRepository
    {
        public JobRepository(SqlConnection connection, Func<SqlTransaction?> transactionProvider)
            : base(connection, transactionProvider)
        {
        }

        public List<Job> GetAll()
        {
            var jobs = new List<Job>();
            const string sql = @"
                SELECT j.JobId,
                       j.JobTitle,
                       j.JobDescription,
                       j.RequiredSkillId,
                       s.SkillName AS RequiredSkillName,
                       j.RequiredExperience,
                       j.RequiredMaxSalary
                FROM dbo.Job j
                INNER JOIN dbo.Skill s ON j.RequiredSkillId = s.SkillNo
                ORDER BY j.JobId ASC;";

            using SqlCommand cmd = CreateCommand(sql);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                jobs.Add(new Job
                {
                    JobId = reader.GetInt32(0),
                    JobTitle = reader.GetString(1),
                    JobDescription = reader.IsDBNull(2) ? null : reader.GetString(2),
                    RequiredSkillId = reader.GetInt32(3),
                    RequiredSkillName = reader.GetString(4),
                    RequiredExperience = reader.GetInt32(5),
                    RequiredMaxSalary = reader.GetDecimal(6)
                });
            }

            return jobs;
        }

        public List<Candidate> GetMatchingCandidates(Job job)
        {
            var candidates = new List<Candidate>();
            const string sql = @"
                SELECT DISTINCT
                       c.CVNo,
                       c.FullName,
                       c.EmailAddress,
                       c.WorkExperienceYear,
                       c.ExpectedSalary
                FROM dbo.Candidate c
                INNER JOIN dbo.CandidateSkill cs ON c.CVNo = cs.CVNo
                WHERE cs.SkillNo = @RequiredSkillId
                  AND c.WorkExperienceYear IS NOT NULL
                  AND c.WorkExperienceYear >= @RequiredExperience
                  AND c.ExpectedSalary IS NOT NULL
                  AND c.ExpectedSalary <= @RequiredMaxSalary
                ORDER BY c.CVNo ASC;";

            using SqlCommand cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@RequiredSkillId", job.RequiredSkillId);
            cmd.Parameters.AddWithValue("@RequiredExperience", job.RequiredExperience);
            cmd.Parameters.AddWithValue("@RequiredMaxSalary", job.RequiredMaxSalary);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                candidates.Add(new Candidate
                {
                    CVNo = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    EmailAddress = reader.GetString(2),
                    WorkExperienceYear = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    ExpectedSalary = reader.IsDBNull(4) ? null : reader.GetDecimal(4)
                });
            }

            return candidates;
        }
    }
}
