using Microsoft.EntityFrameworkCore;
using QuanLyUngTuyen.DAL.Context;
using QuanLyUngTuyen.DAL.Entities;
using QuanLyUngTuyen.DAL.Repositories.Interfaces;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.DAL.Repositories
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly CandidatesDbContext _context;

        public CandidateRepository(CandidatesDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public List<Candidate> GetAll()
        {
            return _context.Candidates
                .AsNoTracking()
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

        public Candidate? GetById(int cvNo)
        {
            return _context.Candidates
                .AsNoTracking()
                .Where(c => c.CVNo == cvNo)
                .Select(c => new Candidate
                {
                    CVNo = c.CVNo,
                    FullName = c.FullName,
                    EmailAddress = c.EmailAddress,
                    WorkExperienceYear = c.WorkExperienceYear,
                    ExpectedSalary = c.ExpectedSalary
                })
                .FirstOrDefault();
        }

        public Candidate? GetByEmail(string email)
        {
            string trimmed = email.Trim();
            return _context.Candidates
                .AsNoTracking()
                .Where(c => c.EmailAddress == trimmed)
                .Select(c => new Candidate
                {
                    CVNo = c.CVNo,
                    FullName = c.FullName,
                    EmailAddress = c.EmailAddress,
                    WorkExperienceYear = c.WorkExperienceYear,
                    ExpectedSalary = c.ExpectedSalary
                })
                .FirstOrDefault();
        }

        public HashSet<int> GetSkillIds(int cvNo)
        {
            return _context.CandidateSkills
                .AsNoTracking()
                .Where(cs => cs.CVNo == cvNo)
                .Select(cs => cs.SkillNo)
                .ToHashSet();
        }

        public int Insert(Candidate candidate)
        {
            var entity = new CandidateEntity
            {
                FullName = candidate.FullName.Trim(),
                EmailAddress = candidate.EmailAddress.Trim(),
                WorkExperienceYear = candidate.WorkExperienceYear,
                ExpectedSalary = candidate.ExpectedSalary
            };

            _context.Candidates.Add(entity);
            _context.SaveChanges();
            return entity.CVNo;
        }

        public void Update(Candidate candidate)
        {
            // Load tracked entity instead of calling Update(detached), so CVNo = 0 is never treated as Added.
            CandidateEntity? entity = _context.Candidates.FirstOrDefault(c => c.CVNo == candidate.CVNo);
            if (entity == null)
            {
                return;
            }

            entity.FullName = candidate.FullName.Trim();
            entity.EmailAddress = candidate.EmailAddress.Trim();
            entity.WorkExperienceYear = candidate.WorkExperienceYear;
            entity.ExpectedSalary = candidate.ExpectedSalary;
        }

        public void Delete(int cvNo)
        {
            CandidateEntity? entity = _context.Candidates.FirstOrDefault(c => c.CVNo == cvNo);
            if (entity != null)
            {
                _context.Candidates.Remove(entity);
            }
        }

        public void ReplaceSkills(int cvNo, IEnumerable<int> skillIds)
        {
            HashSet<int> desiredSkillIds = skillIds.ToHashSet();
            List<CandidateSkillEntity> existing = _context.CandidateSkills
                .Where(cs => cs.CVNo == cvNo)
                .ToList();

            List<CandidateSkillEntity> toRemove = existing
                .Where(cs => !desiredSkillIds.Contains(cs.SkillNo))
                .ToList();

            HashSet<int> existingSkillIds = existing
                .Select(cs => cs.SkillNo)
                .ToHashSet();

            List<CandidateSkillEntity> toAdd = desiredSkillIds
                .Where(skillNo => !existingSkillIds.Contains(skillNo))
                .Select(skillNo => new CandidateSkillEntity
                {
                    CVNo = cvNo,
                    SkillNo = skillNo
                })
                .ToList();

            if (toRemove.Count > 0)
            {
                _context.CandidateSkills.RemoveRange(toRemove);
            }

            if (toAdd.Count > 0)
            {
                _context.CandidateSkills.AddRange(toAdd);
            }
        }

        public void DeleteSkills(int cvNo)
        {
            List<CandidateSkillEntity> existing = _context.CandidateSkills
                .Where(cs => cs.CVNo == cvNo)
                .ToList();

            if (existing.Count > 0)
            {
                _context.CandidateSkills.RemoveRange(existing);
            }
        }
    }
}
