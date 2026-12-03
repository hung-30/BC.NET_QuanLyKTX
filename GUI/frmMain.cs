using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ - MODULE LƯU TRÚ (NGUYỄN XUÂN AN)";
            this.Size = new Size(780, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249);

            Label lblHeader = new Label
            {
                Text = "PHẦN MỀM QUẢN LÝ KÝ TÚC XÁ SINH VIÊN\nModule Quản lý Danh mục & Lưu trú - SV: Nguyễn Xuân An",
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.FromArgb(30, 58, 138),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnPhong = CreateMenuButton("1. QUẢN LÝ TÒA NHÀ & PHÒNG", 45, Color.FromArgb(37, 99, 235));
            btnPhong.Click += (s, e) => new frmQuanLyPhong().ShowDialog();

            Button btnSV = CreateMenuButton("2. QUẢN LÝ HỒ SƠ SINH VIÊN", 285, Color.FromArgb(16, 185, 129));
            btnSV.Click += (s, e) => new frmQuanLySinhVien().ShowDialog();

            Button btnXep = CreateMenuButton("3. XẾP PHÒNG (CHECK-IN / OUT)", 525, Color.FromArgb(217, 119, 6));
            btnXep.Click += (s, e) => new frmXepPhong().ShowDialog();

            this.Controls.AddRange(new Control[] { btnPhong, btnSV, btnXep, lblHeader });
        }

        private Button CreateMenuButton(string text, int left, Color bgColor)
        {
            return new Button
            {
                Text = text,
                Location = new Point(left, 150),
                Size = new Size(210, 140),
                BackColor = bgColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }
    }
}