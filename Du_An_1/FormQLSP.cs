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
    public partial class FormQLSP : Form
    {
        string connectionString = @"Data Source=MAY-08\SQLEXPRESS;Initial Catalog=PhoneShopDB;Trusted_Connection=True;";

        public FormQLSP()
        {
            InitializeComponent();
        }

        private void FormQLSP_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            LoadDuLieuSanPham();
        }

        private void LoadSanPham()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM SanPham";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgv_fqlsp_dssp.DataSource = dt;
            }

            dgv_fqlsp_dssp.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            dgv_fqlsp_dssp.ReadOnly = true;    // Không cho sửa nội dung
            dgv_fqlsp_dssp.AllowUserToDeleteRows = false;  // Không cho xóa dòng
            dgv_fqlsp_dssp.MultiSelect = false;    // Chỉ chọn 1 dòng tại 1 thời điểm
        }
        private void button1_Click(object sender, EventArgs e) // them
        {
            string ten = txt_fqlsp_tensp.Text;
            string hang = txt_fqlsp_hangsp.Text;
            decimal gia = Convert.ToDecimal(txt_fqlsp_giasp.Text);
            string boNho = txt_fqlsp_bnsp.Text;
            int soLuong = Convert.ToInt32(txt_fqlsp_slsp.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO SanPham (TenSanPham, Hang, Gia, BoNho, SoLuongTon)
                         VALUES (@Ten, @Hang, @Gia, @BoNho, @SoLuong)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@Hang", hang);
                cmd.Parameters.AddWithValue("@Gia", gia);
                cmd.Parameters.AddWithValue("@BoNho", boNho);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đã thêm sản phẩm.");
            LoadSanPham();
        }

        private void button2_Click(object sender, EventArgs e) // xoa
        {
            if (dgv_fqlsp_dssp.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn sản phẩm để xóa.");
                return;
            }

            int id = Convert.ToInt32(dgv_fqlsp_dssp.SelectedRows[0].Cells["SanPhamId"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM SanPham WHERE SanPhamId = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đã xóa sản phẩm.");
            LoadSanPham();
        }

        private void button3_Click(object sender, EventArgs e) // sua
        {
            if (dgv_fqlsp_dssp.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn sản phẩm để sửa.");
                return;
            }

            int id = Convert.ToInt32(dgv_fqlsp_dssp.SelectedRows[0].Cells["SanPhamId"].Value);
            string ten = txt_fqlsp_tensp.Text;
            string hang = txt_fqlsp_hangsp.Text;
            decimal gia = Convert.ToDecimal(txt_fqlsp_giasp.Text);
            string boNho = txt_fqlsp_bnsp.Text;
            int soLuong = Convert.ToInt32(txt_fqlsp_slsp.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE SanPham SET TenSanPham = @Ten, Hang = @Hang, Gia = @Gia,
                         BoNho = @BoNho, SoLuongTon = @SoLuong WHERE SanPhamId = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@Hang", hang);
                cmd.Parameters.AddWithValue("@Gia", gia);
                cmd.Parameters.AddWithValue("@BoNho", boNho);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đã cập nhật sản phẩm.");
            LoadSanPham();
        }

        private void button4_Click(object sender, EventArgs e) // lam moi
        {
            LoadSanPham();
        }

        private void dgv_fqlsp_dssp_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_fqlsp_dssp.SelectedRows.Count == 0)
            {
                txt_fqlsp_tensp.Text = "";
                txt_fqlsp_hangsp.Text = "";
                txt_fqlsp_giasp.Text = "";
                txt_fqlsp_bnsp.Text = "";
                txt_fqlsp_slsp.Text = "";
            }
            else
            {
                DataGridViewRow row = dgv_fqlsp_dssp.SelectedRows[0];

                txt_fqlsp_tensp.Text = row.Cells["TenSanPham"].Value?.ToString();
                txt_fqlsp_hangsp.Text = row.Cells["Hang"].Value?.ToString();
                txt_fqlsp_giasp.Text = row.Cells["Gia"].Value?.ToString();
                txt_fqlsp_bnsp.Text = row.Cells["BoNho"].Value?.ToString();
                txt_fqlsp_slsp.Text = row.Cells["SoLuongTon"].Value?.ToString();
            }
        }

        private DataTable dtSanPham;
        private void LoadDuLieuSanPham()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TenSanPham, Hang, Gia, BoNho, SoLuongTon FROM SanPham";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                dtSanPham = new DataTable();
                adapter.Fill(dtSanPham);

                dgv_fqlsp_dssp.DataSource = dtSanPham;
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_fqlsp_tk.Text.Trim().ToLower();

            DataView dv = dtSanPham.DefaultView;
            dv.RowFilter = $"TenSanPham LIKE '%{tuKhoa}%'";
            dgv_fqlsp_dssp.DataSource = dv;
        }

        private void dgv_fqlsp_dssp_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
