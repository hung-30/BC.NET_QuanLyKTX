namespace QuanLyKTX.GUI
{
    partial class frmXepPhong
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStep1 = new System.Windows.Forms.Label();
            this.dgvDanhSachPhong = new System.Windows.Forms.DataGridView();
            this.grpAction = new System.Windows.Forms.GroupBox();
            this.lblPhongDangChon = new System.Windows.Forms.Label();
            this.cboSinhVienChuaCoPhong = new System.Windows.Forms.ComboBox();
            this.dtpNgayVao = new System.Windows.Forms.DateTimePicker();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.lblStep2 = new System.Windows.Forms.Label();
            this.dgvSinhVienTrongPhong = new System.Windows.Forms.DataGridView();
            this.btnCheckOut = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachPhong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVienTrongPhong)).BeginInit();
            this.grpAction.SuspendLayout();
            this.SuspendLayout();

            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Height = 50;
            this.lblTitle.Text = "   NGHIỆP VỤ XẾP PHÒNG (CHECK-IN) & TRẢ PHÒNG (CHECK-OUT)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblStep1.Text = "Bước 1: Chọn phòng trong danh sách bên dưới để xem trạng thái giường trống";
            this.lblStep1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStep1.Location = new System.Drawing.Point(15, 62); this.lblStep1.AutoSize = true;

            this.dgvDanhSachPhong.Location = new System.Drawing.Point(15, 88);
            this.dgvDanhSachPhong.Size = new System.Drawing.Size(970, 185);
            this.dgvDanhSachPhong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSachPhong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachPhong.ReadOnly = true;
            this.dgvDanhSachPhong.AllowUserToAddRows = false;
            this.dgvDanhSachPhong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSachPhong_CellClick);

            this.grpAction.Location = new System.Drawing.Point(15, 282);
            this.grpAction.Size = new System.Drawing.Size(970, 95);
            this.grpAction.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpAction.Text = "Bước 2: Xếp sinh viên mới vào phòng (Check-in)";

            this.lblPhongDangChon.Text = "Phòng đang chọn: Chưa chọn phòng nào";
            this.lblPhongDangChon.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblPhongDangChon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhongDangChon.Location = new System.Drawing.Point(15, 25); this.lblPhongDangChon.AutoSize = true;

            var lblSv = new System.Windows.Forms.Label { Text = "Chọn SV chờ xếp phòng:", Location = new System.Drawing.Point(15, 57), AutoSize = true };
            this.cboSinhVienChuaCoPhong.Location = new System.Drawing.Point(185, 54); this.cboSinhVienChuaCoPhong.Size = new System.Drawing.Size(340, 27);
            this.cboSinhVienChuaCoPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            var lblDate = new System.Windows.Forms.Label { Text = "Ngày vào:", Location = new System.Drawing.Point(545, 57), AutoSize = true };
            this.dtpNgayVao.Location = new System.Drawing.Point(620, 54); this.dtpNgayVao.Size = new System.Drawing.Size(130, 27);
            this.dtpNgayVao.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.btnCheckIn.Text = "Check-in (Xếp phòng)";
            this.btnCheckIn.Location = new System.Drawing.Point(770, 48); this.btnCheckIn.Size = new System.Drawing.Size(180, 36);
            this.btnCheckIn.BackColor = System.Drawing.Color.FromArgb(16, 185, 129); this.btnCheckIn.ForeColor = System.Drawing.Color.White;
            this.btnCheckIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);

            this.grpAction.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblPhongDangChon, lblSv, cboSinhVienChuaCoPhong, lblDate, dtpNgayVao, btnCheckIn
            });

            this.lblStep2.Text = "Danh sách sinh viên đang lưu trú tại phòng đang chọn:";
            this.lblStep2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStep2.Location = new System.Drawing.Point(15, 390); this.lblStep2.AutoSize = true;

            this.btnCheckOut.Text = "Check-out (Trả phòng cho SV đang chọn)";
            this.btnCheckOut.Location = new System.Drawing.Point(695, 384); this.btnCheckOut.Size = new System.Drawing.Size(290, 34);
            this.btnCheckOut.BackColor = System.Drawing.Color.FromArgb(220, 38, 38); this.btnCheckOut.ForeColor = System.Drawing.Color.White;
            this.btnCheckOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCheckOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);

            this.dgvSinhVienTrongPhong.Location = new System.Drawing.Point(15, 424);
            this.dgvSinhVienTrongPhong.Size = new System.Drawing.Size(970, 165);
            this.dgvSinhVienTrongPhong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVienTrongPhong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVienTrongPhong.ReadOnly = true;
            this.dgvSinhVienTrongPhong.AllowUserToAddRows = false;

            this.ClientSize = new System.Drawing.Size(1000, 605);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                dgvSinhVienTrongPhong, btnCheckOut, lblStep2, grpAction, dgvDanhSachPhong, lblStep1, lblTitle
            });
            this.Text = "Xếp phòng & Trả phòng";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmXepPhong_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachPhong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVienTrongPhong)).EndInit();
            this.grpAction.ResumeLayout(false);
            this.grpAction.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle, lblStep1, lblStep2, lblPhongDangChon;
        private System.Windows.Forms.DataGridView dgvDanhSachPhong, dgvSinhVienTrongPhong;
        private System.Windows.Forms.GroupBox grpAction;
        private System.Windows.Forms.ComboBox cboSinhVienChuaCoPhong;
        private System.Windows.Forms.DateTimePicker dtpNgayVao;
        private System.Windows.Forms.Button btnCheckIn, btnCheckOut;
    }
}
