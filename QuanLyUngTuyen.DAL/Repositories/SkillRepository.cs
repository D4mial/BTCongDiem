using Microsoft.EntityFrameworkCore;
using QuanLyUngTuyen.DAL.Context;
using QuanLyUngTuyen.DAL.Repositories.Interfaces;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.DAL.Repositories
{
    public class SkillRepository : ISkillRepository
    {
        private readonly CandidatesDbContext _context;

        public SkillRepository(CandidatesDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public List<Skill> GetAll()
        {
            return _context.Skills
                .AsNoTracking()
                .OrderBy(s => s.SkillNo)
                .Select(s => new Skill
                {
                    SkillNo = s.SkillNo,
                    SkillName = s.SkillName
                })
                .ToList();
        }
    }
}
