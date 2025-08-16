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
    public partial class FormThongKe : Form
    {
        string connectionString = @"Data Source=MAY-08\SQLEXPRESS;Initial Catalog=PhoneShopDB;Trusted_Connection=True;";
        private DataTable dtThongKe = new DataTable();

        public FormThongKe()
        {
            InitializeComponent();
        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            // Khởi tạo ngày mặc định
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;

            // Load danh sách hãng vào ComboBox
            cbHang.Items.Clear();
            cbHang.Items.Add("Tất cả");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT DISTINCT Hang FROM SanPham", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cbHang.Items.Add(reader.GetString(0));
                }
            }

            cbHang.SelectedIndex = 0;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            dgvThongKe.ReadOnly = true;    // Không cho sửa nội dung
            dgvThongKe.AllowUserToDeleteRows = false;  // Không cho xóa dòng
            dgvThongKe.MultiSelect = false;    // Chỉ chọn 1 dòng tại 1 thời điểm
            cbHang.DropDownStyle = ComboBoxStyle.DropDownList; // không cho sửa
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadThongKeSanPham();
        }

        private void LoadThongKeSanPham()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            string hang = cbHang.SelectedItem?.ToString() ?? "Tất cả";
            string tenSanPham = "%" + txtTenSanPham.Text.Trim() + "%";

            dgvThongKe.AutoGenerateColumns = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    sp.SanPhamId,
                    sp.TenSanPham,
                    sp.Hang,
                    SUM(ctdh.SoLuong) AS TongSoLuongBan,
                    SUM(ctdh.SoLuong * ctdh.GiaLucMua) AS TongDoanhThu,
                    AVG(ctdh.GiaLucMua) AS GiaTrungBinh,
                    MAX(dh.NgayDat) AS LanCuoiBan
                FROM DonHang dh
                JOIN ChiTietDonHang ctdh ON dh.DonHangId = ctdh.DonHangId
                JOIN SanPham sp ON ctdh.SanPhamId = sp.SanPhamId
                WHERE dh.TrangThai = N'Đã duyệt'
                  AND dh.NgayDat BETWEEN @TuNgay AND @DenNgay
                  AND (@Hang = N'Tất cả' OR sp.Hang = @Hang)
                  AND sp.TenSanPham LIKE @TenSanPham
                GROUP BY sp.SanPhamId, sp.TenSanPham, sp.Hang
                HAVING SUM(ctdh.SoLuong) > 0
                ORDER BY TongDoanhThu DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay", denNgay);
                        cmd.Parameters.AddWithValue("@Hang", hang);
                        cmd.Parameters.AddWithValue("@TenSanPham", tenSanPham);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvThongKe.DataSource = dtThongKe;

                        dgvThongKe.DataSource = dt;
                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thống kê: " + ex.Message);
            }
        }

        private void btnTimKiemsp_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTenSanPham.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                dgvThongKe.DataSource = dtThongKe; // Hiển thị lại toàn bộ
            }
            else
            {
                DataView dv = dtThongKe.DefaultView;
                dv.RowFilter = $"TenSanPham LIKE '%{tuKhoa}%'";
                dgvThongKe.DataSource = dv;
            }
        }
    }
}
