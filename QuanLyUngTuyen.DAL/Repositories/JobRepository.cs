using Microsoft.EntityFrameworkCore;
using QuanLyUngTuyen.DAL.Context;
using QuanLyUngTuyen.DAL.Repositories.Interfaces;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.DAL.Repositories
{
    public class JobRepository : IJobRepository
    {
        private readonly CandidatesDbContext _context;

        public JobRepository(CandidatesDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public List<Job> GetAll()
        {
            return _context.Jobs
                .AsNoTracking()
                .OrderBy(j => j.JobId)
                .Select(j => new Job
                {
                    JobId = j.JobId,
                    JobTitle = j.JobTitle,
                    JobDescription = j.JobDescription,
                    RequiredSkillId = j.RequiredSkillId,
                    RequiredSkillName = j.RequiredSkill.SkillName,
                    RequiredExperience = j.RequiredExperience,
                    RequiredMaxSalary = j.RequiredMaxSalary
                })
                .ToList();
        }

        public List<Candidate> GetMatchingCandidates(Job job)
        {
            return _context.Candidates
                .AsNoTracking()
                .Where(c => c.CandidateSkills.Any(cs => cs.SkillNo == job.RequiredSkillId)
                            && c.WorkExperienceYear != null
                            && c.WorkExperienceYear >= job.RequiredExperience
                            && c.ExpectedSalary != null
                            && c.ExpectedSalary <= job.RequiredMaxSalary)
                .OrderBy(c => c.CVNo)
                .Select(c => new Candidate
                {
                    CVNo = c.CVNo,
                    FullName = c.FullName,
                    EmailAddress = c.EmailAddress,
                    WorkExperienceYear = c.WorkExperienceYear,
                    ExpectedSalary = c.ExpectedSalary
                })
                .ToList();
        }
    }
}
