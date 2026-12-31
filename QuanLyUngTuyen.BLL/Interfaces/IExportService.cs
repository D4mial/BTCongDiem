using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.BLL.Interfaces
{
    public interface IExportService
    {
        string BuildSuggestedFileName(Job job);
        void ExportMatchingCandidates(string filePath, Job job, IReadOnlyList<Candidate> candidates);
    }
}
