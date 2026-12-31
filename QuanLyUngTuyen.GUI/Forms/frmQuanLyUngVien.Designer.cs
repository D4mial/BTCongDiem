namespace QuanLyUngTuyen.GUI.Forms
{
    partial class frmQuanLyUngVien
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null!;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuTimUngVienPhuHop = new ToolStripMenuItem();
            lblTitle = new Label();
            gbThongTinUngVien = new GroupBox();
            btnXoa = new Button();
            btnCapNhat = new Button();
            clbKyNang = new CheckedListBox();
            lblKyNang = new Label();
            txtMucLuongMongMuon = new TextBox();
            lblMucLuongMongMuon = new Label();
            txtSoNamKinhNghiem = new TextBox();
            lblSoNamKinhNghiem = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            dgvCandidates = new DataGridView();
            colCVNo = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colEmailAddress = new DataGridViewTextBoxColumn();
            colWorkExperienceYear = new DataGridViewTextBoxColumn();
            colExpectedSalary = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            gbThongTinUngVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCandidates).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(940, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuTimUngVienPhuHop });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(76, 20);
            mnuChucNang.Text = "Chức năng";
            // 
            // mnuTimUngVienPhuHop
            // 
            mnuTimUngVienPhuHop.Name = "mnuTimUngVienPhuHop";
            mnuTimUngVienPhuHop.ShortcutKeys = Keys.Control | Keys.F;
            mnuTimUngVienPhuHop.ShowShortcutKeys = true;
            mnuTimUngVienPhuHop.Size = new Size(227, 22);
            mnuTimUngVienPhuHop.Text = "Tìm ứng viên phù hợp";
            mnuTimUngVienPhuHop.Click += mnuTimUngVienPhuHop_Click;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 70, 160);
            lblTitle.Location = new Point(12, 34);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(916, 40);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Quản lý thông tin hồ sơ ứng viên";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbThongTinUngVien
            // 
            gbThongTinUngVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            gbThongTinUngVien.Controls.Add(btnXoa);
            gbThongTinUngVien.Controls.Add(btnCapNhat);
            gbThongTinUngVien.Controls.Add(clbKyNang);
            gbThongTinUngVien.Controls.Add(lblKyNang);
            gbThongTinUngVien.Controls.Add(txtMucLuongMongMuon);
            gbThongTinUngVien.Controls.Add(lblMucLuongMongMuon);
            gbThongTinUngVien.Controls.Add(txtSoNamKinhNghiem);
            gbThongTinUngVien.Controls.Add(lblSoNamKinhNghiem);
            gbThongTinUngVien.Controls.Add(txtEmail);
            gbThongTinUngVien.Controls.Add(lblEmail);
            gbThongTinUngVien.Controls.Add(txtHoTen);
            gbThongTinUngVien.Controls.Add(lblHoTen);
            gbThongTinUngVien.Location = new Point(12, 82);
            gbThongTinUngVien.Name = "gbThongTinUngVien";
            gbThongTinUngVien.Size = new Size(388, 446);
            gbThongTinUngVien.TabIndex = 2;
            gbThongTinUngVien.TabStop = false;
            gbThongTinUngVien.Text = "Thông Tin ứng viên";
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoa.Location = new Point(122, 396);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 32);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCapNhat.Location = new Point(14, 396);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(95, 32);
            btnCapNhat.TabIndex = 10;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // clbKyNang
            // 
            clbKyNang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            clbKyNang.CheckOnClick = true;
            clbKyNang.FormattingEnabled = true;
            clbKyNang.Location = new Point(160, 178);
            clbKyNang.Name = "clbKyNang";
            clbKyNang.Size = new Size(212, 194);
            clbKyNang.TabIndex = 9;
            // 
            // lblKyNang
            // 
            lblKyNang.AutoSize = true;
            lblKyNang.Location = new Point(14, 180);
            lblKyNang.Name = "lblKyNang";
            lblKyNang.Size = new Size(51, 15);
            lblKyNang.TabIndex = 8;
            lblKyNang.Text = "Kỹ Năng";
            // 
            // txtMucLuongMongMuon
            // 
            txtMucLuongMongMuon.Location = new Point(160, 139);
            txtMucLuongMongMuon.Name = "txtMucLuongMongMuon";
            txtMucLuongMongMuon.Size = new Size(212, 23);
            txtMucLuongMongMuon.TabIndex = 7;
            // 
            // lblMucLuongMongMuon
            // 
            lblMucLuongMongMuon.AutoSize = true;
            lblMucLuongMongMuon.Location = new Point(14, 142);
            lblMucLuongMongMuon.Name = "lblMucLuongMongMuon";
            lblMucLuongMongMuon.Size = new Size(131, 15);
            lblMucLuongMongMuon.TabIndex = 6;
            lblMucLuongMongMuon.Text = "Mức lương mong muốn";
            // 
            // txtSoNamKinhNghiem
            // 
            txtSoNamKinhNghiem.Location = new Point(160, 103);
            txtSoNamKinhNghiem.Name = "txtSoNamKinhNghiem";
            txtSoNamKinhNghiem.Size = new Size(212, 23);
            txtSoNamKinhNghiem.TabIndex = 5;
            // 
            // lblSoNamKinhNghiem
            // 
            lblSoNamKinhNghiem.AutoSize = true;
            lblSoNamKinhNghiem.Location = new Point(14, 106);
            lblSoNamKinhNghiem.Name = "lblSoNamKinhNghiem";
            lblSoNamKinhNghiem.Size = new Size(118, 15);
            lblSoNamKinhNghiem.TabIndex = 4;
            lblSoNamKinhNghiem.Text = "Số năm kinh nghiệm";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(160, 67);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(212, 23);
            txtEmail.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(14, 70);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(160, 31);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(212, 23);
            txtHoTen.TabIndex = 1;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(14, 34);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(99, 15);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ Tên Ứng Viên";
            // 
            // dgvCandidates
            // 
            dgvCandidates.AllowUserToAddRows = false;
            dgvCandidates.AllowUserToDeleteRows = false;
            dgvCandidates.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCandidates.AutoGenerateColumns = false;
            dgvCandidates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCandidates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCandidates.Columns.AddRange(new DataGridViewColumn[] { colCVNo, colFullName, colEmailAddress, colWorkExperienceYear, colExpectedSalary });
            dgvCandidates.Location = new Point(412, 90);
            dgvCandidates.MultiSelect = false;
            dgvCandidates.Name = "dgvCandidates";
            dgvCandidates.ReadOnly = true;
            dgvCandidates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCandidates.Size = new Size(516, 438);
            dgvCandidates.TabIndex = 3;
            dgvCandidates.CellClick += dgvCandidates_CellClick;
            dgvCandidates.SelectionChanged += dgvCandidates_SelectionChanged;
            // 
            // colCVNo
            // 
            colCVNo.DataPropertyName = "CVNo";
            colCVNo.FillWeight = 55F;
            colCVNo.HeaderText = "CVNo";
            colCVNo.Name = "colCVNo";
            colCVNo.ReadOnly = true;
            // 
            // colFullName
            // 
            colFullName.DataPropertyName = "FullName";
            colFullName.FillWeight = 130F;
            colFullName.HeaderText = "FullName";
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;
            // 
            // colEmailAddress
            // 
            colEmailAddress.DataPropertyName = "EmailAddress";
            colEmailAddress.FillWeight = 130F;
            colEmailAddress.HeaderText = "EmailAddress";
            colEmailAddress.Name = "colEmailAddress";
            colEmailAddress.ReadOnly = true;
            // 
            // colWorkExperienceYear
            // 
            colWorkExperienceYear.DataPropertyName = "WorkExperienceYear";
            colWorkExperienceYear.FillWeight = 110F;
            colWorkExperienceYear.HeaderText = "WorkExperienceYear";
            colWorkExperienceYear.Name = "colWorkExperienceYear";
            colWorkExperienceYear.ReadOnly = true;
            // 
            // colExpectedSalary
            // 
            colExpectedSalary.DataPropertyName = "ExpectedSalary";
            dataGridViewCellStyle1.Format = "0.##";
            colExpectedSalary.DefaultCellStyle = dataGridViewCellStyle1;
            colExpectedSalary.FillWeight = 100F;
            colExpectedSalary.HeaderText = "ExpectedSalary";
            colExpectedSalary.Name = "colExpectedSalary";
            colExpectedSalary.ReadOnly = true;
            // 
            // frmQuanLyUngVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 540);
            Controls.Add(dgvCandidates);
            Controls.Add(gbThongTinUngVien);
            Controls.Add(lblTitle);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmQuanLyUngVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ứng tuyển";
            Load += frmQuanLyUngVien_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            gbThongTinUngVien.ResumeLayout(false);
            gbThongTinUngVien.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCandidates).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuTimUngVienPhuHop;
        private Label lblTitle;
        private GroupBox gbThongTinUngVien;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblSoNamKinhNghiem;
        private TextBox txtSoNamKinhNghiem;
        private Label lblMucLuongMongMuon;
        private TextBox txtMucLuongMongMuon;
        private Label lblKyNang;
        private CheckedListBox clbKyNang;
        private Button btnCapNhat;
        private Button btnXoa;
        private DataGridView dgvCandidates;
        private DataGridViewTextBoxColumn colCVNo;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colEmailAddress;
        private DataGridViewTextBoxColumn colWorkExperienceYear;
        private DataGridViewTextBoxColumn colExpectedSalary;
    }
}
