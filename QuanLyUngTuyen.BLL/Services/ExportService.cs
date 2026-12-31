using System.Text;
using QuanLyUngTuyen.BLL.Interfaces;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.BLL.Services
{
    public class ExportService : IExportService
    {
        public string BuildSuggestedFileName(Job job)
        {
            if (job == null)
            {
                throw new ArgumentNullException(nameof(job));
            }

            string rawName = $"UngVienPhuHop_{job.JobTitle}";
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                rawName = rawName.Replace(invalid, '_');
            }

            return rawName.Replace(' ', '_') + ".csv";
        }

        public void ExportMatchingCandidates(string filePath, Job job, IReadOnlyList<Candidate> candidates)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Đường dẫn file xuất không hợp lệ.", nameof(filePath));
            }

            if (job == null)
            {
                throw new ArgumentNullException(nameof(job));
            }

            if (candidates == null || candidates.Count == 0)
            {
                throw new InvalidOperationException("Không có ứng viên phù hợp nào để xuất file!");
            }

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            string content = extension == ".txt"
                ? BuildTextReport(job, candidates)
                : BuildCsvContent(candidates);

            File.WriteAllText(filePath, content, new UTF8Encoding(true));
        }

        private static string BuildCsvContent(IReadOnlyList<Candidate> candidates)
        {
            var sb = new StringBuilder();
            sb.AppendLine("CVNo,Họ Và tên,Email,Kinh nghiệm,Mức lương");
            foreach (Candidate c in candidates)
            {
                string exp = c.WorkExperienceYear?.ToString() ?? string.Empty;
                string salary = c.ExpectedSalary?.ToString("0.##") ?? string.Empty;
                sb.AppendLine(string.Join(",",
                    EscapeCsv(c.CVNo.ToString()),
                    EscapeCsv(c.FullName),
                    EscapeCsv(c.EmailAddress),
                    EscapeCsv(exp),
                    EscapeCsv(salary)));
            }
            return sb.ToString();
        }

        private static string BuildTextReport(Job job, IReadOnlyList<Candidate> candidates)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Vị trí ứng tuyển: {job.JobTitle}");
            sb.AppendLine($"Yêu cầu kinh nghiệm ít nhất: {job.RequiredExperience} năm");
            sb.AppendLine($"Mức lương tối đa: {job.RequiredMaxSalary:0.##}");
            sb.AppendLine($"Kỹ năng yêu cầu: {job.RequiredSkillName}");
            sb.AppendLine(new string('-', 80));
            sb.AppendLine($"{"CVNo",-6} {"Họ Và tên",-24} {"Email",-24} {"KN",-6} {"Mức lương",-12}");
            sb.AppendLine(new string('-', 80));
            foreach (Candidate c in candidates)
            {
                string exp = c.WorkExperienceYear?.ToString() ?? string.Empty;
                string salary = c.ExpectedSalary?.ToString("0.##") ?? string.Empty;
                sb.AppendLine($"{c.CVNo,-6} {c.FullName,-24} {c.EmailAddress,-24} {exp,-6} {salary,-12}");
            }
            return sb.ToString();
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }
    }
}
