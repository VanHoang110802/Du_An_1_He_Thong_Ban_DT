using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Du_An_1
{
    public partial class FormQLTK : Form
    {
        string connectionString = @"Data Source=MAY-08\SQLEXPRESS;Initial Catalog=PhoneShopDB;Trusted_Connection=True;";


        public FormQLTK()
        {
            InitializeComponent();
        }

        private void FormQLTK_Load(object sender, EventArgs e)
        {
            LoadDanhSachTaiKhoan();
            LoadLoaiNguoiDung();
            LoadTinhTrang();
        }

        private void LoadLoaiNguoiDung()
        {
            cmb_fqltk_phanquyen.Items.Clear();
            cmb_fqltk_phanquyen.Items.Add("Admin");
            cmb_fqltk_phanquyen.Items.Add("NhanVien");
            cmb_fqltk_phanquyen.Items.Add("KhachHang");
            cmb_fqltk_phanquyen.SelectedIndex = 0; // Mặc định chọn dòng đầu
            cmb_fqltk_phanquyen.DropDownStyle = ComboBoxStyle.DropDownList; // không cho sửa
        }

        private void LoadTinhTrang()
        {
            cmb_fqltk_tinhtrang.Items.Clear();
            cmb_fqltk_tinhtrang.Items.Add("Đang hoạt động");
            cmb_fqltk_tinhtrang.Items.Add("Ngừng hoạt động");
            cmb_fqltk_tinhtrang.SelectedIndex = 0;
            cmb_fqltk_tinhtrang.DropDownStyle = ComboBoxStyle.DropDownList; // không cho sửa
        }

        private void LoadDanhSachTaiKhoan(string tuKhoa = "")
        {
            string query = @"
        SELECT TaiKhoanId, TenDangNhap, HoTen, Email, LoaiNguoiDung, TinhTrang
        FROM TaiKhoan";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvTaiKhoan.DataSource = dt;
            }

            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            dgvTaiKhoan.ReadOnly = true;    // Không cho sửa nội dung
            dgvTaiKhoan.AllowUserToDeleteRows = false;  // Không cho xóa dòng
            dgvTaiKhoan.MultiSelect = false;    // Chỉ chọn 1 dòng tại 1 thời điểm
        }

        private bool KiemTraTrungTenDangNhap(string tenDangNhap)
        {
            string query = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @tdn";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tdn", tenDangNhap);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void button1_Click(object sender, EventArgs e) // them moi tk
        {
            string tenDangNhap = txt_fqltk_tendn.Text.Trim();
            string matKhau = txt_fqltk_mk.Text.Trim();
            string hoTen = txt_fqltk_hoten.Text.Trim();
            string email = txt_fqltk_email.Text.Trim();
            string loai = cmb_fqltk_phanquyen.SelectedItem?.ToString();
            string tinhTrang = cmb_fqltk_tinhtrang.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(loai))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc.");
                return;
            }

            if (KiemTraTrungTenDangNhap(tenDangNhap))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.");
                return;
            }

            string query = @"
        INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, Email, LoaiNguoiDung, TinhTrang)
        VALUES (@tdn, @mk, @ht, @em, @loai, @tt)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tdn", tenDangNhap);
                cmd.Parameters.AddWithValue("@mk", matKhau);
                cmd.Parameters.AddWithValue("@ht", hoTen);
                cmd.Parameters.AddWithValue("@em", email);
                cmd.Parameters.AddWithValue("@loai", loai);
                cmd.Parameters.AddWithValue("@tt", tinhTrang);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm tài khoản thành công!");
            }

            LoadDanhSachTaiKhoan(); // Cập nhật lại danh sách
        }

        private void button3_Click(object sender, EventArgs e) // chi duoc sua tinh trang
        {
            string tenDangNhap = txt_fqltk_tendn.Text.Trim(); // Không cho sửa
            string hoTen = txt_fqltk_hoten.Text.Trim();
            string email = txt_fqltk_email.Text.Trim();
            string loai = cmb_fqltk_phanquyen.SelectedItem?.ToString();
            string tinhTrang = cmb_fqltk_tinhtrang.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Không tìm thấy tài khoản cần sửa.");
                return;
            }

            string query = @"
        UPDATE TaiKhoan
        SET HoTen = @ht, Email = @em, LoaiNguoiDung = @loai, TinhTrang = @tt
        WHERE TenDangNhap = @tdn";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tdn", tenDangNhap);
                cmd.Parameters.AddWithValue("@ht", hoTen);
                cmd.Parameters.AddWithValue("@em", email);
                cmd.Parameters.AddWithValue("@loai", loai);
                cmd.Parameters.AddWithValue("@tt", tinhTrang);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                    MessageBox.Show("Cập nhật tài khoản thành công!");
                else
                    MessageBox.Show("Không tìm thấy tài khoản để cập nhật.");
            }

            LoadDanhSachTaiKhoan(); // Làm mới danh sách
        }

        private void button4_Click(object sender, EventArgs e) // lam moi
        {
            LoadDanhSachTaiKhoan();
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

                txt_fqltk_tendn.Text = row.Cells["TenDangNhap"].Value.ToString();
                txt_fqltk_hoten.Text = row.Cells["HoTen"].Value?.ToString();
                txt_fqltk_email.Text = row.Cells["Email"].Value?.ToString();
                cmb_fqltk_phanquyen.SelectedItem = row.Cells["LoaiNguoiDung"].Value.ToString();
                cmb_fqltk_tinhtrang.SelectedItem = row.Cells["TinhTrang"].Value.ToString();
            }
        }
    }
}
