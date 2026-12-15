
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Baitapbuoi04.Data;
using Baitapbuoi04.Model;

namespace Baitapbuoi04
{
    public partial class Form1 : Form
    {
        TextBox txtHoTen = new TextBox();
        TextBox txtDiem = new TextBox();

        Button btnThem = new Button();
        Button btnSua = new Button();
        Button btnXoa = new Button();
        Button btnTaiLai = new Button();
        Button btnLocDat = new Button();

        DataGridView dgvSinhVien = new DataGridView();
        Label lblTrangThai = new Label();

        public Form1()
        {
            InitializeComponent();

            TaoGiaoDien();

            Load += Form1_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTaiLai.Click += btnTaiLai_Click;
            btnLocDat.Click += btnLocDat_Click;

            dgvSinhVien.SelectionChanged +=
                dgvSinhVien_SelectionChanged;
        }

        // ===== TAO GIAO DIEN =====
        private void TaoGiaoDien()
        {
            Text = "QUẢN LÝ SINH VIÊN";
            Size = new Size(850, 570);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "QUẢN LÝ SINH VIÊN";
            lblTieuDe.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTieuDe.Location = new Point(270, 20);
            lblTieuDe.AutoSize = true;

            Label lblHoTen = new Label();
            lblHoTen.Text = "Họ tên:";
            lblHoTen.Location = new Point(40, 85);
            lblHoTen.AutoSize = true;

            txtHoTen.Location = new Point(130, 80);
            txtHoTen.Size = new Size(250, 30);

            Label lblDiem = new Label();
            lblDiem.Text = "Điểm:";
            lblDiem.Location = new Point(40, 130);
            lblDiem.AutoSize = true;

            txtDiem.Location = new Point(130, 125);
            txtDiem.Size = new Size(250, 30);

            btnThem.Text = "Thêm";
            btnSua.Text = "Sửa";
            btnXoa.Text = "Xóa";
            btnTaiLai.Text = "Tải lại";
            btnLocDat.Text = "Lọc điểm đạt";

            Button[] danhSachNut =
            {
                btnThem, btnSua, btnXoa, btnTaiLai, btnLocDat
            };

            for (int i = 0; i < danhSachNut.Length; i++)
            {
                danhSachNut[i].Location =
                    new Point(40 + i * 155, 180);

                danhSachNut[i].Size = new Size(135, 35);
            }

            dgvSinhVien.Location = new Point(40, 240);
            dgvSinhVien.Size = new Size(750, 230);
            dgvSinhVien.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.AllowUserToAddRows = false;

            lblTrangThai.Location = new Point(40, 490);
            lblTrangThai.Size = new Size(750, 30);
            lblTrangThai.Text = "Sẵn sàng";

            Controls.Add(lblTieuDe);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblDiem);
            Controls.Add(txtDiem);

            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnTaiLai);
            Controls.Add(btnLocDat);

            Controls.Add(dgvSinhVien);
            Controls.Add(lblTrangThai);
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }
        private async Task TaiDanhSach()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> danhSach =
                        await context.Students.ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = danhSach;

                    lblTrangThai.Text =
                        $"Đã tải {danhSach.Count} sinh viên.";

                    lblTrangThai.ForeColor = Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        // ===== TAI LAI =====
        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is Student sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
            }
        }
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem)
                || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    Student sv = new Student
                    {
                        FullName = txtHoTen.Text.Trim(),
                        Grade = diem
                    };

                    context.Students.Add(sv);
                    await context.SaveChangesAsync();
                }

                txtHoTen.Clear();
                txtDiem.Clear();

                await TaiDanhSach();

                lblTrangThai.Text = "Thêm sinh viên thành công!";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem)
                || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv = await context.Students.FindAsync(svChon.Id);

                    if (sv != null)
                    {
                        sv.FullName = txtHoTen.Text.Trim();
                        sv.Grade = diem;

                        await context.SaveChangesAsync();
                    }
                }

                await TaiDanhSach();

                lblTrangThai.Text = "Cập nhật thành công!";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
            }
        }
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv = await context.Students.FindAsync(svChon.Id);

                    if (sv != null)
                    {
                        context.Students.Remove(sv);
                        await context.SaveChangesAsync();
                    }
                }

                txtHoTen.Clear();
                txtDiem.Clear();

                await TaiDanhSach();

                lblTrangThai.Text = "Xóa thành công!";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
            }
        }
        private async void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Student> ketQua =
                        await context.Students
                        .Where(sv => sv.Grade >= 5)
                        .OrderByDescending(sv => sv.Grade)
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ketQua;

                    lblTrangThai.Text =
                        $"Tìm thấy {ketQua.Count} sinh viên đạt.";

                    lblTrangThai.ForeColor = Color.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
            }
        }
    }
}
