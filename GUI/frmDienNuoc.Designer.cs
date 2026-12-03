using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKTX.GUI
{
    partial class frmDienNuoc
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private Label lblTitle, lblThang, lblNam;
        private NumericUpDown numThang, numNam;
        private Button btnTaiDuLieu;
        private GroupBox grpNhap;
        private Label lblChonPhong, lblDienCu, lblDienMoi, lblDonGiaDien;
        private Label lblNuocCu, lblNuocMoi, lblDonGiaNuoc;
        private ComboBox cboPhong;
        private TextBox txtDienCu, txtDienMoi, txtDonGiaDien;
        private TextBox txtNuocCu, txtNuocMoi, txtDonGiaNuoc;
        private Label lblTieuThuDien, lblTienDien, lblTieuThuNuoc, lblTienNuoc;
        private Button btnLuu, btnLamMoi;
        private DataGridView dgvDienNuoc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTitle = new Label();
            lblThang = new Label();
            numThang = new NumericUpDown();
            lblNam = new Label();
            numNam = new NumericUpDown();
            btnTaiDuLieu = new Button();
            grpNhap = new GroupBox();
            lblChonPhong = new Label();
            cboPhong = new ComboBox();
            lblDienCu = new Label();
            txtDienCu = new TextBox();
            lblDienMoi = new Label();
            txtDienMoi = new TextBox();
            lblDonGiaDien = new Label();
            txtDonGiaDien = new TextBox();
            lblTieuThuDien = new Label();
            lblTienDien = new Label();
            lblNuocCu = new Label();
            txtNuocCu = new TextBox();
            lblNuocMoi = new Label();
            txtNuocMoi = new TextBox();
            lblDonGiaNuoc = new Label();
            txtDonGiaNuoc = new TextBox();
            lblTieuThuNuoc = new Label();
            lblTienNuoc = new Label();
            btnLuu = new Button();
            btnLamMoi = new Button();
            dgvDienNuoc = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            grpNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDienNuoc).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(241, 245, 249);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblThang);
            pnlTop.Controls.Add(numThang);
            pnlTop.Controls.Add(lblNam);
            pnlTop.Controls.Add(numNam);
            pnlTop.Controls.Add(btnTaiDuLieu);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1131, 75);
            pnlTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblTitle.Location = new Point(18, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(366, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ ĐIỆN & NƯỚC HÀNG THÁNG";
            // 
            // lblThang
            // 
            lblThang.AutoSize = true;
            lblThang.Font = new Font("Segoe UI", 9.5F);
            lblThang.Location = new Point(640, 24);
            lblThang.Name = "lblThang";
            lblThang.Size = new Size(56, 21);
            lblThang.TabIndex = 1;
            lblThang.Text = "Tháng:";
            // 
            // numThang
            // 
            numThang.Location = new Point(703, 20);
            numThang.Margin = new Padding(3, 4, 3, 4);
            numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThang.Name = "numThang";
            numThang.Size = new Size(69, 27);
            numThang.TabIndex = 2;
            numThang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblNam
            // 
            lblNam.AutoSize = true;
            lblNam.Font = new Font("Segoe UI", 9.5F);
            lblNam.Location = new Point(789, 24);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(47, 21);
            lblNam.TabIndex = 3;
            lblNam.Text = "Năm:";
            // 
            // numNam
            // 
            numNam.Location = new Point(840, 20);
            numNam.Margin = new Padding(3, 4, 3, 4);
            numNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNam.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(91, 27);
            numNam.TabIndex = 4;
            numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // btnTaiDuLieu
            // 
            btnTaiDuLieu.BackColor = Color.FromArgb(37, 99, 235);
            btnTaiDuLieu.FlatStyle = FlatStyle.Flat;
            btnTaiDuLieu.ForeColor = Color.White;
            btnTaiDuLieu.Location = new Point(954, 16);
            btnTaiDuLieu.Margin = new Padding(3, 4, 3, 4);
            btnTaiDuLieu.Name = "btnTaiDuLieu";
            btnTaiDuLieu.Size = new Size(154, 43);
            btnTaiDuLieu.TabIndex = 5;
            btnTaiDuLieu.Text = "Tải dữ liệu";
            btnTaiDuLieu.UseVisualStyleBackColor = false;
            btnTaiDuLieu.Click += btnTaiDuLieu_Click;
            // 
            // grpNhap
            // 
            grpNhap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpNhap.Controls.Add(lblChonPhong);
            grpNhap.Controls.Add(cboPhong);
            grpNhap.Controls.Add(lblDienCu);
            grpNhap.Controls.Add(txtDienCu);
            grpNhap.Controls.Add(lblDienMoi);
            grpNhap.Controls.Add(txtDienMoi);
            grpNhap.Controls.Add(lblDonGiaDien);
            grpNhap.Controls.Add(txtDonGiaDien);
            grpNhap.Controls.Add(lblTieuThuDien);
            grpNhap.Controls.Add(lblTienDien);
            grpNhap.Controls.Add(lblNuocCu);
            grpNhap.Controls.Add(txtNuocCu);
            grpNhap.Controls.Add(lblNuocMoi);
            grpNhap.Controls.Add(txtNuocMoi);
            grpNhap.Controls.Add(lblDonGiaNuoc);
            grpNhap.Controls.Add(txtDonGiaNuoc);
            grpNhap.Controls.Add(lblTieuThuNuoc);
            grpNhap.Controls.Add(lblTienNuoc);
            grpNhap.Controls.Add(btnLuu);
            grpNhap.Controls.Add(btnLamMoi);
            grpNhap.Font = new Font("Segoe UI", 9.5F);
            grpNhap.Location = new Point(16, 91);
            grpNhap.Margin = new Padding(3, 4, 3, 4);
            grpNhap.Name = "grpNhap";
            grpNhap.Padding = new Padding(3, 4, 3, 4);
            grpNhap.Size = new Size(360, 633);
            grpNhap.TabIndex = 1;
            grpNhap.TabStop = false;
            grpNhap.Text = "Ghi nhận chỉ số phòng";
            // 
            // lblChonPhong
            // 
            lblChonPhong.AutoSize = true;
            lblChonPhong.Location = new Point(18, 40);
            lblChonPhong.Name = "lblChonPhong";
            lblChonPhong.Size = new Size(99, 21);
            lblChonPhong.TabIndex = 0;
            lblChonPhong.Text = "Chọn phòng:";
            // 
            // cboPhong
            // 
            cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhong.Location = new Point(18, 71);
            cboPhong.Margin = new Padding(3, 4, 3, 4);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(319, 29);
            cboPhong.TabIndex = 1;
            // 
            // lblDienCu
            // 
            lblDienCu.AutoSize = true;
            lblDienCu.Location = new Point(18, 123);
            lblDienCu.Name = "lblDienCu";
            lblDienCu.Size = new Size(110, 21);
            lblDienCu.TabIndex = 2;
            lblDienCu.Text = "Chỉ số điện cũ:";
            // 
            // txtDienCu
            // 
            txtDienCu.Location = new Point(18, 153);
            txtDienCu.Margin = new Padding(3, 4, 3, 4);
            txtDienCu.Name = "txtDienCu";
            txtDienCu.Size = new Size(150, 29);
            txtDienCu.TabIndex = 3;
            txtDienCu.TextChanged += ChiSo_TextChanged;
            // 
            // lblDienMoi
            // 
            lblDienMoi.AutoSize = true;
            lblDienMoi.Location = new Point(185, 123);
            lblDienMoi.Name = "lblDienMoi";
            lblDienMoi.Size = new Size(122, 21);
            lblDienMoi.TabIndex = 4;
            lblDienMoi.Text = "Chỉ số điện mới:";
            // 
            // txtDienMoi
            // 
            txtDienMoi.Location = new Point(185, 153);
            txtDienMoi.Margin = new Padding(3, 4, 3, 4);
            txtDienMoi.Name = "txtDienMoi";
            txtDienMoi.Size = new Size(153, 29);
            txtDienMoi.TabIndex = 5;
            txtDienMoi.TextChanged += ChiSo_TextChanged;
            // 
            // lblDonGiaDien
            // 
            lblDonGiaDien.AutoSize = true;
            lblDonGiaDien.Location = new Point(18, 203);
            lblDonGiaDien.Name = "lblDonGiaDien";
            lblDonGiaDien.Size = new Size(163, 21);
            lblDonGiaDien.TabIndex = 6;
            lblDonGiaDien.Text = "Đơn giá điện (đ/kWh):";
            // 
            // txtDonGiaDien
            // 
            txtDonGiaDien.Location = new Point(18, 233);
            txtDonGiaDien.Margin = new Padding(3, 4, 3, 4);
            txtDonGiaDien.Name = "txtDonGiaDien";
            txtDonGiaDien.Size = new Size(319, 29);
            txtDonGiaDien.TabIndex = 7;
            txtDonGiaDien.Text = "3500";
            txtDonGiaDien.TextChanged += ChiSo_TextChanged;
            // 
            // lblTieuThuDien
            // 
            lblTieuThuDien.ForeColor = Color.FromArgb(30, 64, 175);
            lblTieuThuDien.Location = new Point(18, 280);
            lblTieuThuDien.Name = "lblTieuThuDien";
            lblTieuThuDien.Size = new Size(160, 29);
            lblTieuThuDien.TabIndex = 8;
            lblTieuThuDien.Text = "Tiêu thụ: 0 kWh";
            // 
            // lblTienDien
            // 
            lblTienDien.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTienDien.ForeColor = Color.FromArgb(220, 38, 38);
            lblTienDien.Location = new Point(183, 280);
            lblTienDien.Name = "lblTienDien";
            lblTienDien.Size = new Size(160, 29);
            lblTienDien.TabIndex = 9;
            lblTienDien.Text = "Tiền: 0 đ";
            // 
            // lblNuocCu
            // 
            lblNuocCu.AutoSize = true;
            lblNuocCu.Location = new Point(18, 327);
            lblNuocCu.Name = "lblNuocCu";
            lblNuocCu.Size = new Size(115, 21);
            lblNuocCu.TabIndex = 10;
            lblNuocCu.Text = "Chỉ số nước cũ:";
            // 
            // txtNuocCu
            // 
            txtNuocCu.Location = new Point(18, 357);
            txtNuocCu.Margin = new Padding(3, 4, 3, 4);
            txtNuocCu.Name = "txtNuocCu";
            txtNuocCu.Size = new Size(150, 29);
            txtNuocCu.TabIndex = 11;
            txtNuocCu.TextChanged += ChiSo_TextChanged;
            // 
            // lblNuocMoi
            // 
            lblNuocMoi.AutoSize = true;
            lblNuocMoi.Location = new Point(185, 327);
            lblNuocMoi.Name = "lblNuocMoi";
            lblNuocMoi.Size = new Size(127, 21);
            lblNuocMoi.TabIndex = 12;
            lblNuocMoi.Text = "Chỉ số nước mới:";
            // 
            // txtNuocMoi
            // 
            txtNuocMoi.Location = new Point(185, 357);
            txtNuocMoi.Margin = new Padding(3, 4, 3, 4);
            txtNuocMoi.Name = "txtNuocMoi";
            txtNuocMoi.Size = new Size(153, 29);
            txtNuocMoi.TabIndex = 13;
            txtNuocMoi.TextChanged += ChiSo_TextChanged;
            // 
            // lblDonGiaNuoc
            // 
            lblDonGiaNuoc.AutoSize = true;
            lblDonGiaNuoc.Location = new Point(18, 407);
            lblDonGiaNuoc.Name = "lblDonGiaNuoc";
            lblDonGiaNuoc.Size = new Size(156, 21);
            lblDonGiaNuoc.TabIndex = 14;
            lblDonGiaNuoc.Text = "Đơn giá nước (đ/m³):";
            // 
            // txtDonGiaNuoc
            // 
            txtDonGiaNuoc.Location = new Point(18, 437);
            txtDonGiaNuoc.Margin = new Padding(3, 4, 3, 4);
            txtDonGiaNuoc.Name = "txtDonGiaNuoc";
            txtDonGiaNuoc.Size = new Size(319, 29);
            txtDonGiaNuoc.TabIndex = 15;
            txtDonGiaNuoc.Text = "15000";
            txtDonGiaNuoc.TextChanged += ChiSo_TextChanged;
            // 
            // lblTieuThuNuoc
            // 
            lblTieuThuNuoc.ForeColor = Color.FromArgb(30, 64, 175);
            lblTieuThuNuoc.Location = new Point(18, 487);
            lblTieuThuNuoc.Name = "lblTieuThuNuoc";
            lblTieuThuNuoc.Size = new Size(160, 29);
            lblTieuThuNuoc.TabIndex = 16;
            lblTieuThuNuoc.Text = "Tiêu thụ: 0 m³";
            // 
            // lblTienNuoc
            // 
            lblTienNuoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTienNuoc.ForeColor = Color.FromArgb(220, 38, 38);
            lblTienNuoc.Location = new Point(183, 487);
            lblTienNuoc.Name = "lblTienNuoc";
            lblTienNuoc.Size = new Size(160, 29);
            lblTienNuoc.TabIndex = 17;
            lblTienNuoc.Text = "Tiền: 0 đ";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(22, 163, 74);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(18, 549);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(206, 53);
            btnLuu.TabIndex = 18;
            btnLuu.Text = "Lưu & Tính tiền";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(235, 549);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(103, 53);
            btnLamMoi.TabIndex = 19;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // dgvDienNuoc
            // 
            dgvDienNuoc.AllowUserToAddRows = false;
            dgvDienNuoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDienNuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDienNuoc.ColumnHeadersHeight = 29;
            dgvDienNuoc.Location = new Point(391, 100);
            dgvDienNuoc.Margin = new Padding(3, 4, 3, 4);
            dgvDienNuoc.Name = "dgvDienNuoc";
            dgvDienNuoc.ReadOnly = true;
            dgvDienNuoc.RowHeadersWidth = 51;
            dgvDienNuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDienNuoc.Size = new Size(722, 624);
            dgvDienNuoc.TabIndex = 0;
            dgvDienNuoc.CellClick += dgvDienNuoc_CellClick;
            // 
            // frmDienNuoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 747);
            Controls.Add(dgvDienNuoc);
            Controls.Add(grpNhap);
            Controls.Add(pnlTop);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmDienNuoc";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Điện & Nước — Ký Túc Xá";
            Load += frmDienNuoc_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            grpNhap.ResumeLayout(false);
            grpNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDienNuoc).EndInit();
            ResumeLayout(false);
        }
    }
}
