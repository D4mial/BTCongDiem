namespace QuanLyUngTuyen.GUI.Forms
{
    partial class frmTimUngVien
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
            lblViTriUngTuyen = new Label();
            cmbViTriUngTuyen = new ComboBox();
            gbThongTinMoTa = new GroupBox();
            txtSkill = new TextBox();
            lblSkill = new Label();
            txtMucLuong = new TextBox();
            lblMucLuong = new Label();
            txtYeuCauKinhNghiem = new TextBox();
            lblYeuCauKinhNghiem = new Label();
            lblUngVienPhuHop = new Label();
            dgvUngVienPhuHop = new DataGridView();
            colCVNo = new DataGridViewTextBoxColumn();
            colHoVaTen = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colKinhNghiem = new DataGridViewTextBoxColumn();
            colMucLuong = new DataGridViewTextBoxColumn();
            btnExport = new Button();
            gbThongTinMoTa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUngVienPhuHop).BeginInit();
            SuspendLayout();
            // 
            // lblViTriUngTuyen
            // 
            lblViTriUngTuyen.AutoSize = true;
            lblViTriUngTuyen.Location = new Point(20, 26);
            lblViTriUngTuyen.Name = "lblViTriUngTuyen";
            lblViTriUngTuyen.Size = new Size(92, 15);
            lblViTriUngTuyen.TabIndex = 0;
            lblViTriUngTuyen.Text = "Vị trí ứng tuyển";
            // 
            // cmbViTriUngTuyen
            // 
            cmbViTriUngTuyen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbViTriUngTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbViTriUngTuyen.FormattingEnabled = true;
            cmbViTriUngTuyen.Location = new Point(135, 22);
            cmbViTriUngTuyen.Name = "cmbViTriUngTuyen";
            cmbViTriUngTuyen.Size = new Size(360, 23);
            cmbViTriUngTuyen.TabIndex = 1;
            cmbViTriUngTuyen.SelectedIndexChanged += cmbViTriUngTuyen_SelectedIndexChanged;
            // 
            // gbThongTinMoTa
            // 
            gbThongTinMoTa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbThongTinMoTa.Controls.Add(txtSkill);
            gbThongTinMoTa.Controls.Add(lblSkill);
            gbThongTinMoTa.Controls.Add(txtMucLuong);
            gbThongTinMoTa.Controls.Add(lblMucLuong);
            gbThongTinMoTa.Controls.Add(txtYeuCauKinhNghiem);
            gbThongTinMoTa.Controls.Add(lblYeuCauKinhNghiem);
            gbThongTinMoTa.Location = new Point(20, 62);
            gbThongTinMoTa.Name = "gbThongTinMoTa";
            gbThongTinMoTa.Size = new Size(720, 140);
            gbThongTinMoTa.TabIndex = 2;
            gbThongTinMoTa.TabStop = false;
            gbThongTinMoTa.Text = "Thông tin mô tả";
            // 
            // txtSkill
            // 
            txtSkill.Location = new Point(196, 99);
            txtSkill.Name = "txtSkill";
            txtSkill.ReadOnly = true;
            txtSkill.Size = new Size(320, 23);
            txtSkill.TabIndex = 5;
            // 
            // lblSkill
            // 
            lblSkill.AutoSize = true;
            lblSkill.Location = new Point(16, 102);
            lblSkill.Name = "lblSkill";
            lblSkill.Size = new Size(28, 15);
            lblSkill.TabIndex = 4;
            lblSkill.Text = "Skill";
            // 
            // txtMucLuong
            // 
            txtMucLuong.Location = new Point(196, 63);
            txtMucLuong.Name = "txtMucLuong";
            txtMucLuong.ReadOnly = true;
            txtMucLuong.Size = new Size(160, 23);
            txtMucLuong.TabIndex = 3;
            // 
            // lblMucLuong
            // 
            lblMucLuong.AutoSize = true;
            lblMucLuong.Location = new Point(16, 66);
            lblMucLuong.Name = "lblMucLuong";
            lblMucLuong.Size = new Size(64, 15);
            lblMucLuong.TabIndex = 2;
            lblMucLuong.Text = "Mức lương";
            // 
            // txtYeuCauKinhNghiem
            // 
            txtYeuCauKinhNghiem.Location = new Point(196, 27);
            txtYeuCauKinhNghiem.Name = "txtYeuCauKinhNghiem";
            txtYeuCauKinhNghiem.ReadOnly = true;
            txtYeuCauKinhNghiem.Size = new Size(160, 23);
            txtYeuCauKinhNghiem.TabIndex = 1;
            // 
            // lblYeuCauKinhNghiem
            // 
            lblYeuCauKinhNghiem.AutoSize = true;
            lblYeuCauKinhNghiem.Location = new Point(16, 30);
            lblYeuCauKinhNghiem.Name = "lblYeuCauKinhNghiem";
            lblYeuCauKinhNghiem.Size = new Size(158, 15);
            lblYeuCauKinhNghiem.TabIndex = 0;
            lblYeuCauKinhNghiem.Text = "Yêu cầu kinh nghiệm ít nhất";
            // 
            // lblUngVienPhuHop
            // 
            lblUngVienPhuHop.AutoSize = true;
            lblUngVienPhuHop.Location = new Point(20, 216);
            lblUngVienPhuHop.Name = "lblUngVienPhuHop";
            lblUngVienPhuHop.Size = new Size(105, 15);
            lblUngVienPhuHop.TabIndex = 3;
            lblUngVienPhuHop.Text = "Ứng viên phù hợp";
            // 
            // dgvUngVienPhuHop
            // 
            dgvUngVienPhuHop.AllowUserToAddRows = false;
            dgvUngVienPhuHop.AllowUserToDeleteRows = false;
            dgvUngVienPhuHop.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUngVienPhuHop.AutoGenerateColumns = false;
            dgvUngVienPhuHop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUngVienPhuHop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUngVienPhuHop.Columns.AddRange(new DataGridViewColumn[] { colCVNo, colHoVaTen, colEmail, colKinhNghiem, colMucLuong });
            dgvUngVienPhuHop.Location = new Point(20, 240);
            dgvUngVienPhuHop.MultiSelect = false;
            dgvUngVienPhuHop.Name = "dgvUngVienPhuHop";
            dgvUngVienPhuHop.ReadOnly = true;
            dgvUngVienPhuHop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUngVienPhuHop.Size = new Size(720, 220);
            dgvUngVienPhuHop.TabIndex = 4;
            // 
            // colCVNo
            // 
            colCVNo.DataPropertyName = "CVNo";
            colCVNo.FillWeight = 60F;
            colCVNo.HeaderText = "CVNo";
            colCVNo.Name = "colCVNo";
            colCVNo.ReadOnly = true;
            // 
            // colHoVaTen
            // 
            colHoVaTen.DataPropertyName = "FullName";
            colHoVaTen.FillWeight = 130F;
            colHoVaTen.HeaderText = "Họ Và tên";
            colHoVaTen.Name = "colHoVaTen";
            colHoVaTen.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "EmailAddress";
            colEmail.FillWeight = 130F;
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colKinhNghiem
            // 
            colKinhNghiem.DataPropertyName = "WorkExperienceYear";
            colKinhNghiem.FillWeight = 90F;
            colKinhNghiem.HeaderText = "Kinh nghiệm";
            colKinhNghiem.Name = "colKinhNghiem";
            colKinhNghiem.ReadOnly = true;
            // 
            // colMucLuong
            // 
            colMucLuong.DataPropertyName = "ExpectedSalary";
            dataGridViewCellStyle1.Format = "0.##";
            colMucLuong.DefaultCellStyle = dataGridViewCellStyle1;
            colMucLuong.FillWeight = 100F;
            colMucLuong.HeaderText = "Mức lương";
            colMucLuong.Name = "colMucLuong";
            colMucLuong.ReadOnly = true;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExport.Location = new Point(640, 472);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(100, 32);
            btnExport.TabIndex = 5;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // frmTimUngVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 520);
            Controls.Add(btnExport);
            Controls.Add(dgvUngVienPhuHop);
            Controls.Add(lblUngVienPhuHop);
            Controls.Add(gbThongTinMoTa);
            Controls.Add(cmbViTriUngTuyen);
            Controls.Add(lblViTriUngTuyen);
            Name = "frmTimUngVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmTimUngVien";
            Load += frmTimUngVien_Load;
            gbThongTinMoTa.ResumeLayout(false);
            gbThongTinMoTa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUngVienPhuHop).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblViTriUngTuyen;
        private ComboBox cmbViTriUngTuyen;
        private GroupBox gbThongTinMoTa;
        private Label lblYeuCauKinhNghiem;
        private TextBox txtYeuCauKinhNghiem;
        private Label lblMucLuong;
        private TextBox txtMucLuong;
        private Label lblSkill;
        private TextBox txtSkill;
        private Label lblUngVienPhuHop;
        private DataGridView dgvUngVienPhuHop;
        private DataGridViewTextBoxColumn colCVNo;
        private DataGridViewTextBoxColumn colHoVaTen;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colKinhNghiem;
        private DataGridViewTextBoxColumn colMucLuong;
        private Button btnExport;
    }
}
