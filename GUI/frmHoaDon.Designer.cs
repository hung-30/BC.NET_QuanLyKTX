using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKTX.GUI
{
    partial class frmHoaDon
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabMain;
        private TabPage tabHoaDon, tabThongKe;
        private Label lblThangHD, lblNamHD, lblTrangThaiHD, lblNamTK;
        private NumericUpDown numThang, numNam, numNamTK;
        private ComboBox cboTrangThai;
        private Button btnTaiHD, btnPhatSinh, btnDaThu, btnConNo, btnXemTK;
        private DataGridView dgvHoaDon, dgvThongKe;
        private Label lblTongHD, lblDaThu, lblConNo, lblTongNam;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabMain = new TabControl();
            tabHoaDon = new TabPage();
            lblThangHD = new Label();
            numThang = new NumericUpDown();
            lblNamHD = new Label();
            numNam = new NumericUpDown();
            lblTrangThaiHD = new Label();
            cboTrangThai = new ComboBox();
            btnTaiHD = new Button();
            btnPhatSinh = new Button();
            dgvHoaDon = new DataGridView();
            lblTongHD = new Label();
            lblDaThu = new Label();
            lblConNo = new Label();
            btnDaThu = new Button();
            btnConNo = new Button();
            tabThongKe = new TabPage();
            lblNamTK = new Label();
            numNamTK = new NumericUpDown();
            btnXemTK = new Button();
            dgvThongKe = new DataGridView();
            lblTongNam = new Label();
            tabMain.SuspendLayout();
            tabHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            tabThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNamTK).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabMain.Controls.Add(tabHoaDon);
            tabMain.Controls.Add(tabThongKe);
            tabMain.Font = new Font("Segoe UI", 9.5F);
            tabMain.Location = new Point(0, 0);
            tabMain.Margin = new Padding(3, 4, 3, 4);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1149, 733);
            tabMain.TabIndex = 0;
            // 
            // tabHoaDon
            // 
            tabHoaDon.BackColor = Color.White;
            tabHoaDon.Controls.Add(lblThangHD);
            tabHoaDon.Controls.Add(numThang);
            tabHoaDon.Controls.Add(lblNamHD);
            tabHoaDon.Controls.Add(numNam);
            tabHoaDon.Controls.Add(lblTrangThaiHD);
            tabHoaDon.Controls.Add(cboTrangThai);
            tabHoaDon.Controls.Add(btnTaiHD);
            tabHoaDon.Controls.Add(btnPhatSinh);
            tabHoaDon.Controls.Add(dgvHoaDon);
            tabHoaDon.Controls.Add(lblTongHD);
            tabHoaDon.Controls.Add(lblDaThu);
            tabHoaDon.Controls.Add(lblConNo);
            tabHoaDon.Controls.Add(btnDaThu);
            tabHoaDon.Controls.Add(btnConNo);
            tabHoaDon.Location = new Point(4, 30);
            tabHoaDon.Margin = new Padding(3, 4, 3, 4);
            tabHoaDon.Name = "tabHoaDon";
            tabHoaDon.Size = new Size(1141, 699);
            tabHoaDon.TabIndex = 0;
            tabHoaDon.Text = "Hóa đơn & Thanh toán";
            // 
            // lblThangHD
            // 
            lblThangHD.AutoSize = true;
            lblThangHD.Location = new Point(18, 24);
            lblThangHD.Name = "lblThangHD";
            lblThangHD.Size = new Size(56, 21);
            lblThangHD.TabIndex = 0;
            lblThangHD.Text = "Tháng:";
            // 
            // numThang
            // 
            numThang.Location = new Point(80, 20);
            numThang.Margin = new Padding(3, 4, 3, 4);
            numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThang.Name = "numThang";
            numThang.Size = new Size(63, 29);
            numThang.TabIndex = 1;
            numThang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblNamHD
            // 
            lblNamHD.AutoSize = true;
            lblNamHD.Location = new Point(158, 24);
            lblNamHD.Name = "lblNamHD";
            lblNamHD.Size = new Size(47, 21);
            lblNamHD.TabIndex = 2;
            lblNamHD.Text = "Năm:";
            // 
            // numNam
            // 
            numNam.Location = new Point(208, 20);
            numNam.Margin = new Padding(3, 4, 3, 4);
            numNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNam.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(82, 29);
            numNam.TabIndex = 3;
            numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // lblTrangThaiHD
            // 
            lblTrangThaiHD.AutoSize = true;
            lblTrangThaiHD.Location = new Point(306, 24);
            lblTrangThaiHD.Name = "lblTrangThaiHD";
            lblTrangThaiHD.Size = new Size(82, 21);
            lblTrangThaiHD.TabIndex = 4;
            lblTrangThaiHD.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Đã thu", "Còn nợ" });
            cboTrangThai.Location = new Point(394, 20);
            cboTrangThai.Margin = new Padding(3, 4, 3, 4);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(142, 29);
            cboTrangThai.TabIndex = 5;
            // 
            // btnTaiHD
            // 
            btnTaiHD.BackColor = Color.FromArgb(37, 99, 235);
            btnTaiHD.FlatStyle = FlatStyle.Flat;
            btnTaiHD.ForeColor = Color.White;
            btnTaiHD.Location = new Point(554, 17);
            btnTaiHD.Margin = new Padding(3, 4, 3, 4);
            btnTaiHD.Name = "btnTaiHD";
            btnTaiHD.Size = new Size(109, 32);
            btnTaiHD.TabIndex = 6;
            btnTaiHD.Text = "Tải DS";
            btnTaiHD.UseVisualStyleBackColor = false;
            btnTaiHD.Click += btnTaiHD_Click;
            // 
            // btnPhatSinh
            // 
            btnPhatSinh.BackColor = Color.FromArgb(124, 58, 237);
            btnPhatSinh.FlatStyle = FlatStyle.Flat;
            btnPhatSinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPhatSinh.ForeColor = Color.White;
            btnPhatSinh.Location = new Point(874, 17);
            btnPhatSinh.Margin = new Padding(3, 4, 3, 4);
            btnPhatSinh.Name = "btnPhatSinh";
            btnPhatSinh.Size = new Size(240, 43);
            btnPhatSinh.TabIndex = 7;
            btnPhatSinh.Text = "+ Phát sinh HĐ tháng";
            btnPhatSinh.UseVisualStyleBackColor = false;
            btnPhatSinh.Click += btnPhatSinh_Click;
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.ColumnHeadersHeight = 29;
            dgvHoaDon.Location = new Point(18, 77);
            dgvHoaDon.Margin = new Padding(3, 4, 3, 4);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.RowHeadersWidth = 51;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Size = new Size(1097, 520);
            dgvHoaDon.TabIndex = 8;
            // 
            // lblTongHD
            // 
            lblTongHD.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongHD.AutoSize = true;
            lblTongHD.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongHD.Location = new Point(18, 621);
            lblTongHD.Name = "lblTongHD";
            lblTongHD.Size = new Size(166, 23);
            lblTongHD.TabIndex = 9;
            lblTongHD.Text = "Tổng phát sinh: 0 đ";
            // 
            // lblDaThu
            // 
            lblDaThu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDaThu.AutoSize = true;
            lblDaThu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDaThu.ForeColor = Color.FromArgb(22, 163, 74);
            lblDaThu.Location = new Point(286, 621);
            lblDaThu.Name = "lblDaThu";
            lblDaThu.Size = new Size(100, 23);
            lblDaThu.TabIndex = 10;
            lblDaThu.Text = "Đã thu: 0 đ";
            // 
            // lblConNo
            // 
            lblConNo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblConNo.AutoSize = true;
            lblConNo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConNo.ForeColor = Color.FromArgb(220, 38, 38);
            lblConNo.Location = new Point(537, 621);
            lblConNo.Name = "lblConNo";
            lblConNo.Size = new Size(103, 23);
            lblConNo.TabIndex = 11;
            lblConNo.Text = "Còn nợ: 0 đ";
            // 
            // btnDaThu
            // 
            btnDaThu.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDaThu.BackColor = Color.FromArgb(22, 163, 74);
            btnDaThu.FlatStyle = FlatStyle.Flat;
            btnDaThu.ForeColor = Color.White;
            btnDaThu.Location = new Point(777, 613);
            btnDaThu.Margin = new Padding(3, 4, 3, 4);
            btnDaThu.Name = "btnDaThu";
            btnDaThu.Size = new Size(171, 48);
            btnDaThu.TabIndex = 12;
            btnDaThu.Text = "Xác nhận Đã thu";
            btnDaThu.UseVisualStyleBackColor = false;
            btnDaThu.Click += btnDaThu_Click;
            // 
            // btnConNo
            // 
            btnConNo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConNo.BackColor = Color.FromArgb(220, 38, 38);
            btnConNo.FlatStyle = FlatStyle.Flat;
            btnConNo.ForeColor = Color.White;
            btnConNo.Location = new Point(960, 613);
            btnConNo.Margin = new Padding(3, 4, 3, 4);
            btnConNo.Name = "btnConNo";
            btnConNo.Size = new Size(155, 48);
            btnConNo.TabIndex = 13;
            btnConNo.Text = "Đánh dấu Còn nợ";
            btnConNo.UseVisualStyleBackColor = false;
            btnConNo.Click += btnConNo_Click;
            // 
            // tabThongKe
            // 
            tabThongKe.BackColor = Color.White;
            tabThongKe.Controls.Add(lblNamTK);
            tabThongKe.Controls.Add(numNamTK);
            tabThongKe.Controls.Add(btnXemTK);
            tabThongKe.Controls.Add(dgvThongKe);
            tabThongKe.Controls.Add(lblTongNam);
            tabThongKe.Location = new Point(4, 30);
            tabThongKe.Margin = new Padding(3, 4, 3, 4);
            tabThongKe.Name = "tabThongKe";
            tabThongKe.Size = new Size(1141, 699);
            tabThongKe.TabIndex = 1;
            tabThongKe.Text = "Thống kê doanh thu theo tháng";
            // 
            // lblNamTK
            // 
            lblNamTK.AutoSize = true;
            lblNamTK.Location = new Point(18, 24);
            lblNamTK.Name = "lblNamTK";
            lblNamTK.Size = new Size(150, 21);
            lblNamTK.TabIndex = 0;
            lblNamTK.Text = "Chọn năm thống kê:";
            // 
            // numNamTK
            // 
            numNamTK.Location = new Point(177, 20);
            numNamTK.Margin = new Padding(3, 4, 3, 4);
            numNamTK.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNamTK.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            numNamTK.Name = "numNamTK";
            numNamTK.Size = new Size(97, 29);
            numNamTK.TabIndex = 1;
            numNamTK.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // btnXemTK
            // 
            btnXemTK.BackColor = Color.FromArgb(37, 99, 235);
            btnXemTK.FlatStyle = FlatStyle.Flat;
            btnXemTK.ForeColor = Color.White;
            btnXemTK.Location = new Point(291, 17);
            btnXemTK.Margin = new Padding(3, 4, 3, 4);
            btnXemTK.Name = "btnXemTK";
            btnXemTK.Size = new Size(160, 43);
            btnXemTK.TabIndex = 2;
            btnXemTK.Text = "Xem thống kê";
            btnXemTK.UseVisualStyleBackColor = false;
            btnXemTK.Click += btnXemTK_Click;
            // 
            // dgvThongKe
            // 
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.ColumnHeadersHeight = 29;
            dgvThongKe.Location = new Point(18, 77);
            dgvThongKe.Margin = new Padding(3, 4, 3, 4);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.ReadOnly = true;
            dgvThongKe.RowHeadersWidth = 51;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.Size = new Size(1097, 520);
            dgvThongKe.TabIndex = 3;
            // 
            // lblTongNam
            // 
            lblTongNam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongNam.AutoSize = true;
            lblTongNam.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTongNam.ForeColor = Color.FromArgb(30, 64, 175);
            lblTongNam.Location = new Point(18, 621);
            lblTongNam.Name = "lblTongNam";
            lblTongNam.Size = new Size(339, 25);
            lblTongNam.TabIndex = 4;
            lblTongNam.Text = "Tổng doanh thu đã thu trong năm: 0 đ";
            // 
            // frmHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1149, 733);
            Controls.Add(tabMain);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmHoaDon";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Hóa đơn & Thống kê Doanh thu — Ký Túc Xá";
            Load += frmHoaDon_Load;
            tabMain.ResumeLayout(false);
            tabHoaDon.ResumeLayout(false);
            tabHoaDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            tabThongKe.ResumeLayout(false);
            tabThongKe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNamTK).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
        }
    }
}
