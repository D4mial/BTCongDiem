using QuanLyUngTuyen.BLL.Interfaces;
using QuanLyUngTuyen.BLL.Services;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.GUI.Forms
{
    public partial class frmTimUngVien : Form
    {
        private readonly IJobService _jobService = new JobService();
        private readonly IExportService _exportService = new ExportService();
        private List<Candidate> _matchingCandidates = new();

        public frmTimUngVien()
        {
            InitializeComponent();
        }

        private void frmTimUngVien_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            try
            {
                List<Job> jobs = _jobService.GetAllJobs();
                cmbViTriUngTuyen.DisplayMember = "JobTitle";
                cmbViTriUngTuyen.ValueMember = "JobId";
                cmbViTriUngTuyen.DataSource = jobs;

                if (jobs.Count > 0)
                {
                    cmbViTriUngTuyen.SelectedIndex = 0;
                    DisplayJobAndMatches(jobs[0]);
                }
                else
                {
                    ClearJobDetails();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách vị trí ứng tuyển từ SQL Server.\n\nChi tiết: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbViTriUngTuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (cmbViTriUngTuyen.SelectedItem is Job selectedJob)
            {
                try
                {
                    DisplayJobAndMatches(selectedJob);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể tìm ứng viên phù hợp.\n\nChi tiết: " + ex.Message,
                        "Lỗi cơ sở dữ liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else
            {
                ClearJobDetails();
            }
        }

        private void DisplayJobAndMatches(Job job)
        {
            txtYeuCauKinhNghiem.Text = job.RequiredExperience.ToString();
            txtMucLuong.Text = job.RequiredMaxSalary.ToString("0.##");
            txtSkill.Text = job.RequiredSkillName;

            _matchingCandidates = _jobService.GetMatchingCandidates(job);
            dgvUngVienPhuHop.DataSource = null;
            dgvUngVienPhuHop.DataSource = _matchingCandidates;
        }

        private void ClearJobDetails()
        {
            txtYeuCauKinhNghiem.Clear();
            txtMucLuong.Clear();
            txtSkill.Clear();
            _matchingCandidates = new List<Candidate>();
            dgvUngVienPhuHop.DataSource = null;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (cmbViTriUngTuyen.SelectedItem is not Job selectedJob)
            {
                MessageBox.Show("Chưa có vị trí ứng tuyển nào được chọn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_matchingCandidates.Count == 0)
            {
                MessageBox.Show("Không có ứng viên phù hợp nào để xuất file!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Title = "Xuất danh sách ứng viên phù hợp",
                Filter = "CSV UTF-8 (*.csv)|*.csv|Text file (*.txt)|*.txt",
                FileName = _exportService.BuildSuggestedFileName(selectedJob)
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _exportService.ExportMatchingCandidates(saveDialog.FileName, selectedJob, _matchingCandidates);

                MessageBox.Show(
                    $"Đã xuất {_matchingCandidates.Count} ứng viên ra file:\n{saveDialog.FileName}",
                    "Xuất file thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xuất file.\n\nChi tiết: " + ex.Message,
                    "Lỗi xuất file",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
