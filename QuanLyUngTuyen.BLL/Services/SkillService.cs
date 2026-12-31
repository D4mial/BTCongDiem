using QuanLyUngTuyen.BLL.Interfaces;
using QuanLyUngTuyen.DAL.UnitOfWork;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.BLL.Services
{
    public class SkillService : ISkillService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;

        public SkillService() : this(new SqlUnitOfWorkFactory())
        {
        }

        public SkillService(IUnitOfWorkFactory unitOfWorkFactory)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
        }

        public List<Skill> GetAllSkills()
        {
            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            return uow.Skills.GetAll();
        }
    }
}
