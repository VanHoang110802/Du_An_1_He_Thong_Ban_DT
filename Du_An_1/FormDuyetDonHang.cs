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
    public partial class FormDuyetDonHang : Form
    {
        string connectionString = @"Data Source=MAY-08\SQLEXPRESS;Initial Catalog=PhoneShopDB;Trusted_Connection=True;";

        public FormDuyetDonHang()
        {
            InitializeComponent();
        }

        private void FormDuyetDonHang_Load(object sender, EventArgs e)
        {
            LoadDonHang();
        }

        private void LoadDonHang()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DonHangId, NgayDat, TongTien, TrangThai FROM DonHang";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgv_fddh_dsdhcd.DataSource = dt;
            }

            dgv_fddh_dsdhcd.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            dgv_fddh_dsdhcd.ReadOnly = true;    // Không cho sửa nội dung
            dgv_fddh_dsdhcd.AllowUserToDeleteRows = false;  // Không cho xóa dòng
            dgv_fddh_dsdhcd.MultiSelect = false;    // Chỉ chọn 1 dòng tại 1 thời điểm
        }

        private void btn_fddh_xn_Click(object sender, EventArgs e)
        {
            if (dgv_fddh_dsdhcd.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để xác nhận.");
                return;
            }

            int donHangId = Convert.ToInt32(dgv_fddh_dsdhcd.SelectedRows[0].Cells["DonHangId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE DonHang SET TrangThai = N'Đã duyệt' WHERE DonHangId = @DonHangId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DonHangId", donHangId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đơn hàng đã được xác nhận.");
            LoadDonHang(); // Tải lại danh sách
        }

        private void btn_fddh_kxn_Click(object sender, EventArgs e)
        {
            if (dgv_fddh_dsdhcd.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để từ chối.");
                return;
            }

            int donHangId = Convert.ToInt32(dgv_fddh_dsdhcd.SelectedRows[0].Cells["DonHangId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE DonHang SET TrangThai = N'Từ chối' WHERE DonHangId = @DonHangId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DonHangId", donHangId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đơn hàng đã bị từ chối.");
            LoadDonHang(); // Tải lại danh sách
        }
    }
}
