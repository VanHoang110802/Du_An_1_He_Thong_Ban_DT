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
    public partial class FormXemDonHang : Form
    {
        string connectionString = @"Data Source=MAY-08\SQLEXPRESS;Initial Catalog=PhoneShopDB;Trusted_Connection=True;";


        public FormXemDonHang()
        {
            InitializeComponent();
        }

        private void FormXemDonHang_Load(object sender, EventArgs e)
        {
            int currentUserId = Session.TaiKhoanId;
            LoadDonHang(currentUserId);

            dgv_fxdm_dsdh.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            dgv_fxdm_dsdh.ReadOnly = true;    // Không cho sửa nội dung
            dgv_fxdm_dsdh.AllowUserToDeleteRows = false;  // Không cho xóa dòng
            dgv_fxdm_dsdh.MultiSelect = false;    // Chỉ chọn 1 dòng tại 1 thời điểm
        }

        private void LoadDonHang(int taiKhoanId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query;

                if (Session.LoaiNguoiDung == "KhachHang")
                {
                    query = @"SELECT DonHangId, NgayDat, TongTien, TrangThai
                      FROM DonHang
                      WHERE TaiKhoanId = @TaiKhoanId
                      ORDER BY NgayDat DESC";
                }
                else
                {
                    // Nhân viên hoặc quản lý → xem tất cả đơn hàng
                    query = @"SELECT DonHangId, NgayDat, TongTien, TrangThai, TaiKhoanId
                      FROM DonHang
                      ORDER BY NgayDat DESC";
                }

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                if (Session.LoaiNguoiDung == "KhachHang")
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@TaiKhoanId", Session.TaiKhoanId);
                }

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgv_fxdm_dsdh.DataSource = dt;
            }

            dgv_fxdm_dsdh.Columns["DonHangId"].HeaderText = "Mã đơn";
            dgv_fxdm_dsdh.Columns["NgayDat"].HeaderText = "Ngày đặt";
            dgv_fxdm_dsdh.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgv_fxdm_dsdh.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private void LoadChiTietDonHang(int donHangId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT c.SanPhamId, s.TenSanPham, c.SoLuong, c.GiaLucMua,
                                (c.SoLuong * c.GiaLucMua) AS ThanhTien
                                FROM ChiTietDonHang c
                                JOIN SanPham s ON c.SanPhamId = s.SanPhamId
                                WHERE c.DonHangId = @DonHangId";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@DonHangId", donHangId);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgv_fxdm_ctdsdh.DataSource = dt;
            }
        }

        private void dgv_fxdm_dsdh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int donHangId = Convert.ToInt32(dgv_fxdm_dsdh.Rows[e.RowIndex].Cells["DonHangId"].Value);
                LoadChiTietDonHang(donHangId);
            }
        }
    }
}
