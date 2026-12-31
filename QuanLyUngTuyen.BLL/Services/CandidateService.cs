using System.Net.Mail;
using QuanLyUngTuyen.BLL.Interfaces;
using QuanLyUngTuyen.DAL.UnitOfWork;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.BLL.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;

        public CandidateService() : this(new EfUnitOfWorkFactory())
        {
        }

        public CandidateService(IUnitOfWorkFactory unitOfWorkFactory)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
        }

        public List<Candidate> GetAllCandidates()
        {
            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            return uow.Candidates.GetAll();
        }

        public Candidate? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            return uow.Candidates.GetByEmail(email.Trim());
        }

        public HashSet<int> GetSkillIdsByCandidate(int cvNo)
        {
            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            return uow.Candidates.GetSkillIds(cvNo);
        }

        public int AddCandidate(Candidate candidate, IEnumerable<int> skillIds)
        {
            ValidateCandidate(candidate);

            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            uow.BeginTransaction();
            try
            {
                Candidate? existing = uow.Candidates.GetByEmail(candidate.EmailAddress);
                if (existing != null)
                {
                    throw new InvalidOperationException("Email này đã tồn tại trong hệ thống!");
                }

                int newCvNo = uow.Candidates.Insert(candidate);
                uow.Candidates.ReplaceSkills(newCvNo, skillIds ?? Enumerable.Empty<int>());
                uow.SaveChanges();
                uow.Commit();
                return newCvNo;
            }
            catch
            {
                uow.Rollback();
                throw;
            }
        }

        public void UpdateCandidate(Candidate candidate, IEnumerable<int> skillIds)
        {
            ValidateCandidate(candidate);

            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            uow.BeginTransaction();
            try
            {
                Candidate? current = uow.Candidates.GetById(candidate.CVNo);
                if (current == null)
                {
                    throw new InvalidOperationException($"Không tìm thấy ứng viên có CVNo = {candidate.CVNo}.");
                }

                Candidate? existingByEmail = uow.Candidates.GetByEmail(candidate.EmailAddress);
                if (existingByEmail != null && existingByEmail.CVNo != candidate.CVNo)
                {
                    throw new InvalidOperationException("Email này đã tồn tại cho một ứng viên khác!");
                }

                uow.Candidates.Update(candidate);
                uow.Candidates.ReplaceSkills(candidate.CVNo, skillIds ?? Enumerable.Empty<int>());
                uow.SaveChanges();
                uow.Commit();
            }
            catch
            {
                uow.Rollback();
                throw;
            }
        }

        public void DeleteCandidate(int cvNo)
        {
            using IUnitOfWork uow = _unitOfWorkFactory.Create();
            uow.BeginTransaction();
            try
            {
                Candidate? existing = uow.Candidates.GetById(cvNo);
                if (existing == null)
                {
                    throw new InvalidOperationException($"Không tìm thấy ứng viên có CVNo = {cvNo} để xóa.");
                }

                uow.Candidates.DeleteSkills(cvNo);
                uow.Candidates.Delete(cvNo);
                uow.SaveChanges();
                uow.Commit();
            }
            catch
            {
                uow.Rollback();
                throw;
            }
        }

        private static void ValidateCandidate(Candidate candidate)
        {
            if (candidate == null)
            {
                throw new ArgumentNullException(nameof(candidate));
            }

            candidate.FullName = candidate.FullName?.Trim() ?? string.Empty;
            candidate.EmailAddress = candidate.EmailAddress?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(candidate.FullName))
            {
                throw new ArgumentException("Vui lòng nhập họ tên ứng viên!");
            }

            if (string.IsNullOrWhiteSpace(candidate.EmailAddress) || !IsValidEmail(candidate.EmailAddress))
            {
                throw new ArgumentException("Vui lòng nhập địa chỉ email hợp lệ!");
            }

            if (candidate.WorkExperienceYear.HasValue && candidate.WorkExperienceYear.Value < 0)
            {
                throw new ArgumentException("Số năm kinh nghiệm phải là số nguyên không âm!");
            }

            if (candidate.ExpectedSalary.HasValue && candidate.ExpectedSalary.Value < 0)
            {
                throw new ArgumentException("Mức lương mong muốn phải là số không âm!");
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return string.Equals(addr.Address, email, StringComparison.Ordinal);
            }
            catch
            {
                return false;
            }
        }
    }
}
