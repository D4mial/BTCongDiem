using QuanLyUngTuyen.BLL.Interfaces;
using QuanLyUngTuyen.BLL.Services;
using QuanLyUngTuyen.DTO;

namespace QuanLyUngTuyen.GUI.Forms
{
    public partial class frmQuanLyUngVien : Form
    {
        private readonly ICandidateService _candidateService = new CandidateService();
        private readonly ISkillService _skillService = new SkillService();

        private int? _selectedCVNo;
        private string? _selectedOriginalEmail;
        private bool _isLoadingData;

        public frmQuanLyUngVien()
        {
            InitializeComponent();
        }

        private void frmQuanLyUngVien_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            try
            {
                LoadSkills();
                LoadCandidates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối hoặc tải dữ liệu từ SQL Server.\n" +
                    "Vui lòng kiểm tra lại chuỗi kết nối trong App.config và đảm bảo database 'Candidates' đã được tạo.\n\n" +
                    "Chi tiết: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadSkills()
        {
            clbKyNang.Items.Clear();
            List<Skill> skills = _skillService.GetAllSkills();
            foreach (Skill skill in skills)
            {
                clbKyNang.Items.Add(skill, false);
            }
        }

        private void LoadCandidates(int? selectCvNo = null)
        {
            _isLoadingData = true;
            try
            {
                List<Candidate> candidates = _candidateService.GetAllCandidates();
                dgvCandidates.DataSource = null;
                dgvCandidates.DataSource = candidates;

                if (candidates.Count == 0)
                {
                    ClearInputs();
                    return;
                }

                int targetIndex = 0;
                if (selectCvNo.HasValue)
                {
                    int foundIndex = candidates.FindIndex(c => c.CVNo == selectCvNo.Value);
                    if (foundIndex >= 0)
                    {
                        targetIndex = foundIndex;
                    }
                }

                dgvCandidates.ClearSelection();
                dgvCandidates.Rows[targetIndex].Selected = true;
                dgvCandidates.CurrentCell = dgvCandidates.Rows[targetIndex].Cells[0];
            }
            finally
            {
                _isLoadingData = false;
            }

            DisplaySelectedCandidate();
        }

        private void DisplaySelectedCandidate()
        {
            if (_isLoadingData || dgvCandidates.CurrentRow?.DataBoundItem is not Candidate candidate)
            {
                return;
            }

            _selectedCVNo = candidate.CVNo;
            _selectedOriginalEmail = candidate.EmailAddress;

            txtHoTen.Text = candidate.FullName;
            txtEmail.Text = candidate.EmailAddress;
            txtSoNamKinhNghiem.Text = candidate.WorkExperienceYear?.ToString() ?? string.Empty;
            txtMucLuongMongMuon.Text = candidate.ExpectedSalary?.ToString("0.##") ?? string.Empty;

            try
            {
                HashSet<int> candidateSkillIds = _candidateService.GetSkillIdsByCandidate(candidate.CVNo);
                for (int i = 0; i < clbKyNang.Items.Count; i++)
                {
                    if (clbKyNang.Items[i] is Skill skill)
                    {
                        clbKyNang.SetItemChecked(i, candidateSkillIds.Contains(skill.SkillNo));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách kỹ năng của ứng viên.\n\nChi tiết: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            _selectedCVNo = null;
            _selectedOriginalEmail = null;

            txtHoTen.Clear();
            txtEmail.Clear();
            txtSoNamKinhNghiem.Clear();
            txtMucLuongMongMuon.Clear();

            for (int i = 0; i < clbKyNang.Items.Count; i++)
            {
                clbKyNang.SetItemChecked(i, false);
            }
        }

        private void dgvCandidates_SelectionChanged(object sender, EventArgs e)
        {
            if (!_isLoadingData)
            {
                DisplaySelectedCandidate();
            }
        }

        private void dgvCandidates_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!_isLoadingData && e.RowIndex >= 0)
            {
                DisplaySelectedCandidate();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!TryBuildCandidateFromInputs(out Candidate inputCandidate))
            {
                return;
            }

            List<int> selectedSkillIds = GetCheckedSkillIds();

            try
            {
                Candidate? existingByEmail = _candidateService.GetByEmail(inputCandidate.EmailAddress);

                if (_selectedCVNo.HasValue &&
                    string.Equals(inputCandidate.EmailAddress, _selectedOriginalEmail, StringComparison.OrdinalIgnoreCase))
                {
                    inputCandidate.CVNo = _selectedCVNo.Value;
                    _candidateService.UpdateCandidate(inputCandidate, selectedSkillIds);
                    LoadCandidates(inputCandidate.CVNo);
                    MessageBox.Show("Cập nhật thông tin ứng viên thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (existingByEmail != null && (!_selectedCVNo.HasValue || existingByEmail.CVNo != _selectedCVNo.Value))
                {
                    MessageBox.Show("Email này đã tồn tại cho một ứng viên khác!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                if (_selectedCVNo.HasValue)
                {
                    DialogResult choice = MessageBox.Show(
                        "Email mới chưa có trong hệ thống.\n\n" +
                        "- Chọn 'Yes' để cập nhật email và thông tin cho ứng viên đang chọn.\n" +
                        "- Chọn 'No' để thêm mới một ứng viên.\n" +
                        "- Chọn 'Cancel' để hủy.",
                        "Xác nhận thao tác",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (choice == DialogResult.Cancel)
                    {
                        return;
                    }

                    if (choice == DialogResult.Yes)
                    {
                        inputCandidate.CVNo = _selectedCVNo.Value;
                        _candidateService.UpdateCandidate(inputCandidate, selectedSkillIds);
                        LoadCandidates(inputCandidate.CVNo);
                        MessageBox.Show("Cập nhật thông tin ứng viên thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                int newCvNo = _candidateService.AddCandidate(inputCandidate, selectedSkillIds);
                LoadCandidates(newCvNo);
                MessageBox.Show("Thêm mới ứng viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu thông tin ứng viên.\n\nChi tiết: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!_selectedCVNo.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một ứng viên cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa ứng viên '{txtHoTen.Text.Trim()}' (CVNo: {_selectedCVNo.Value}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _candidateService.DeleteCandidate(_selectedCVNo.Value);
                LoadCandidates();
                MessageBox.Show("Đã xóa ứng viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa ứng viên.\n\nChi tiết: " + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void mnuTimUngVienPhuHop_Click(object sender, EventArgs e)
        {
            using var frm = new frmTimUngVien();
            frm.ShowDialog(this);
        }

        private bool TryBuildCandidateFromInputs(out Candidate candidate)
        {
            candidate = new Candidate();

            int? workExperience = null;
            string expText = txtSoNamKinhNghiem.Text.Trim();
            if (!string.IsNullOrEmpty(expText))
            {
                if (!int.TryParse(expText, out int parsedExp) || parsedExp < 0)
                {
                    MessageBox.Show("Số năm kinh nghiệm phải là số nguyên không âm (hoặc để trống)!",
                        "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoNamKinhNghiem.Focus();
                    return false;
                }
                workExperience = parsedExp;
            }

            decimal? expectedSalary = null;
            string salaryText = txtMucLuongMongMuon.Text.Trim();
            if (!string.IsNullOrEmpty(salaryText))
            {
                if (!decimal.TryParse(salaryText, out decimal parsedSalary) || parsedSalary < 0)
                {
                    MessageBox.Show("Mức lương mong muốn phải là số không âm (hoặc để trống)!",
                        "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMucLuongMongMuon.Focus();
                    return false;
                }
                expectedSalary = parsedSalary;
            }

            candidate.FullName = txtHoTen.Text.Trim();
            candidate.EmailAddress = txtEmail.Text.Trim();
            candidate.WorkExperienceYear = workExperience;
            candidate.ExpectedSalary = expectedSalary;
            return true;
        }

        private List<int> GetCheckedSkillIds()
        {
            var skillIds = new List<int>();
            foreach (object item in clbKyNang.CheckedItems)
            {
                if (item is Skill skill)
                {
                    skillIds.Add(skill.SkillNo);
                }
            }
            return skillIds;
        }
    }
}
