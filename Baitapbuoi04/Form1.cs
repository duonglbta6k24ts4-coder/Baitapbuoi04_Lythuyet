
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
        TextBox txtTenLop = new TextBox();

        ComboBox cboLop = new ComboBox();

        Button btnThem = new Button();
        Button btnSua = new Button();
        Button btnXoa = new Button();
        Button btnTaiLai = new Button();
        Button btnLocLop = new Button();
        Button btnThemLop = new Button();

        DataGridView dgvSinhVien = new DataGridView();
        Label lblTrangThai = new Label();

        int? maSinhVienChon = null;

        public Form1()
        {
            InitializeComponent();

            TaoGiaoDien();

            Load += Form1_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTaiLai.Click += btnTaiLai_Click;
            btnLocLop.Click += btnLocLop_Click;
            btnThemLop.Click += btnThemLop_Click;

            dgvSinhVien.SelectionChanged +=
                dgvSinhVien_SelectionChanged;
        }
        private void TaoGiaoDien()
        {
            Text = "QUẢN LÝ SINH VIÊN VÀ LỚP HỌC";
            Size = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTieuDe = new Label();
            lblTieuDe.Text = "QUẢN LÝ SINH VIÊN";
            lblTieuDe.Font =
                new Font("Arial", 18, FontStyle.Bold);
            lblTieuDe.Location = new Point(350, 20);
            lblTieuDe.AutoSize = true;

            Label lblHoTen = new Label();
            lblHoTen.Text = "Họ tên:";
            lblHoTen.Location = new Point(40, 80);
            lblHoTen.AutoSize = true;

            txtHoTen.Location = new Point(130, 75);
            txtHoTen.Size = new Size(250, 30);

            Label lblDiem = new Label();
            lblDiem.Text = "Điểm:";
            lblDiem.Location = new Point(40, 120);
            lblDiem.AutoSize = true;

            txtDiem.Location = new Point(130, 115);
            txtDiem.Size = new Size(250, 30);

            Label lblLop = new Label();
            lblLop.Text = "Lớp:";
            lblLop.Location = new Point(40, 160);
            lblLop.AutoSize = true;

            cboLop.Location = new Point(130, 155);
            cboLop.Size = new Size(250, 30);
            cboLop.DropDownStyle =
                ComboBoxStyle.DropDownList;

            btnThem.Text = "Thêm";
            btnSua.Text = "Sửa";
            btnXoa.Text = "Xóa";
            btnTaiLai.Text = "Tải lại";
            btnLocLop.Text = "Lọc theo lớp";

            Button[] dsNut =
            {
                btnThem, btnSua, btnXoa,
                btnTaiLai, btnLocLop
            };

            for (int i = 0; i < dsNut.Length; i++)
            {
                dsNut[i].Location =
                    new Point(40 + i * 155, 205);

                dsNut[i].Size = new Size(135, 35);
            }
            Label lblQuanLyLop = new Label();
            lblQuanLyLop.Text = "THÊM LỚP HỌC";
            lblQuanLyLop.Font =
                new Font("Arial", 11, FontStyle.Bold);
            lblQuanLyLop.Location =
                new Point(40, 265);
            lblQuanLyLop.AutoSize = true;

            Label lblTenLop = new Label();
            lblTenLop.Text = "Tên lớp:";
            lblTenLop.Location = new Point(40, 305);
            lblTenLop.AutoSize = true;

            txtTenLop.Location =
                new Point(130, 300);
            txtTenLop.Size = new Size(250, 30);

            btnThemLop.Text = "Thêm lớp";
            btnThemLop.Location =
                new Point(400, 298);
            btnThemLop.Size = new Size(120, 35);
            dgvSinhVien.Location =
                new Point(40, 355);

            dgvSinhVien.Size =
                new Size(900, 220);

            dgvSinhVien.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSinhVien.ReadOnly = true;

            dgvSinhVien.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSinhVien.MultiSelect = false;

            dgvSinhVien.AllowUserToAddRows = false;

            lblTrangThai.Location =
                new Point(40, 590);

            lblTrangThai.Size =
                new Size(900, 30);

            lblTrangThai.Text = "Sẵn sàng";

            Controls.Add(lblTieuDe);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblDiem);
            Controls.Add(txtDiem);
            Controls.Add(lblLop);
            Controls.Add(cboLop);

            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnTaiLai);
            Controls.Add(btnLocLop);

            Controls.Add(lblQuanLyLop);
            Controls.Add(lblTenLop);
            Controls.Add(txtTenLop);
            Controls.Add(btnThemLop);

            Controls.Add(dgvSinhVien);
            Controls.Add(lblTrangThai);
        }
        private async void Form1_Load(
            object sender, EventArgs e)
        {
            await TaiDanhSachLop();
            await TaiDanhSach();
        }
        private async Task TaiDanhSachLop()
        {
            using (var context = new AppDbContext())
            {
                var danhSachLop =
                    await context.Classes
                    .OrderBy(l => l.Name)
                    .ToListAsync();

                cboLop.DataSource = null;

                cboLop.DataSource = danhSachLop;
                cboLop.DisplayMember = "Name";
                cboLop.ValueMember = "Id";
            }
        }
        private async Task TaiDanhSach()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var danhSach =
                        await context.Students
                        .Include(sv => sv.Class)
                        .Select(sv => new StudentHienThi
                        {
                            Id = sv.Id,
                            FullName = sv.FullName,
                            Grade = sv.Grade,
                            ClassId = sv.ClassId,
                            TenLop = sv.Class.Name
                        })
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = danhSach;

                    DinhDangBang();

                    lblTrangThai.Text =
                        $"Đã tải {danhSach.Count} sinh viên.";

                    lblTrangThai.ForeColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = Color.Red;
            }
        }
        private void DinhDangBang()
        {
            if (dgvSinhVien.Columns.Count == 0)
                return;

            dgvSinhVien.Columns["Id"].HeaderText =
                "Mã sinh viên";

            dgvSinhVien.Columns["FullName"].HeaderText =
                "Họ tên";

            dgvSinhVien.Columns["Grade"].HeaderText =
                "Điểm";

            dgvSinhVien.Columns["ClassId"].Visible = false;

            dgvSinhVien.Columns["TenLop"].HeaderText =
                "Tên lớp";
        }
        private async void btnThemLop_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập tên lớp!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    string tenLop = txtTenLop.Text.Trim();

                    bool daTonTai =
                        await context.Classes
                        .AnyAsync(l => l.Name == tenLop);

                    if (daTonTai)
                    {
                        MessageBox.Show("Lớp đã tồn tại!");
                        return;
                    }

                    Class lop = new Class
                    {
                        Name = tenLop
                    };

                    context.Classes.Add(lop);

                    await context.SaveChangesAsync();
                }

                txtTenLop.Clear();

                await TaiDanhSachLop();

                lblTrangThai.Text = "Thêm lớp thành công!";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private async void btnThem_Click(
            object sender, EventArgs e)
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

            if (cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng tạo và chọn lớp!");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    Student sv = new Student
                    {
                        FullName = txtHoTen.Text.Trim(),
                        Grade = diem,
                        ClassId = Convert.ToInt32(
                            cboLop.SelectedValue)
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
                MessageBox.Show(ex.Message);
            }
        }
        private async void btnSua_Click(
            object sender, EventArgs e)
        {
            if (maSinhVienChon == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!");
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
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            if (cboLop.SelectedValue == null)
                return;

            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv =
                        await context.Students.FindAsync(
                            maSinhVienChon.Value);

                    if (sv != null)
                    {
                        sv.FullName = txtHoTen.Text.Trim();
                        sv.Grade = diem;

                        sv.ClassId = Convert.ToInt32(
                            cboLop.SelectedValue);

                        await context.SaveChangesAsync();
                    }
                }

                await TaiDanhSach();

                lblTrangThai.Text = "Cập nhật thành công!";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private async void btnXoa_Click(
            object sender, EventArgs e)
        {
            if (maSinhVienChon == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                using (var context = new AppDbContext())
                {
                    Student? sv =
                        await context.Students.FindAsync(
                            maSinhVienChon.Value);

                    if (sv != null)
                    {
                        context.Students.Remove(sv);

                        await context.SaveChangesAsync();
                    }
                }

                maSinhVienChon = null;

                txtHoTen.Clear();
                txtDiem.Clear();

                await TaiDanhSach();

                lblTrangThai.Text = "Xóa thành công!";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private async void btnLocLop_Click(
            object sender, EventArgs e)
        {
            if (cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return;
            }

            try
            {
                int maLop = Convert.ToInt32(
                    cboLop.SelectedValue);

                using (var context = new AppDbContext())
                {
                    var ketQua =
                        await context.Students
                        .Where(sv => sv.ClassId == maLop)
                        .Select(sv => new StudentHienThi
                        {
                            Id = sv.Id,
                            FullName = sv.FullName,
                            Grade = sv.Grade,
                            ClassId = sv.ClassId,
                            TenLop = sv.Class.Name
                        })
                        .ToListAsync();

                    dgvSinhVien.DataSource = null;
                    dgvSinhVien.DataSource = ketQua;

                    DinhDangBang();

                    lblTrangThai.Text =
                        $"Tìm thấy {ketQua.Count} sinh viên.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private async void btnTaiLai_Click(
            object sender, EventArgs e)
        {
            maSinhVienChon = null;

            txtHoTen.Clear();
            txtDiem.Clear();

            await TaiDanhSachLop();
            await TaiDanhSach();
        }
        private void dgvSinhVien_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem
                is StudentHienThi sv)
            {
                maSinhVienChon = sv.Id;

                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();

                cboLop.SelectedValue = sv.ClassId;
            }
        }
        private class StudentHienThi
        {
            public int Id { get; set; }

            public string FullName { get; set; } = "";

            public double Grade { get; set; }

            public int ClassId { get; set; }

            public string TenLop { get; set; } = "";
        }
    }
}
