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
    public partial class FormVoucher : Form
    {
        string connectionString = @"Data Source=MAY-08\SQLEXPRESS;Initial Catalog=PhoneShopDB;Trusted_Connection=True;";


        DataTable dtVoucher;

        public FormVoucher()
        {
            InitializeComponent();
        }

        private void FormVoucher_Load(object sender, EventArgs e)
        {
            LoadVoucherList();
        }

        private void LoadVoucherList(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Voucher";
                if (!string.IsNullOrEmpty(keyword))
                    query += " WHERE TenVoucher LIKE @keyword";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                if (!string.IsNullOrEmpty(keyword))
                    adapter.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgv_frmvch_dsvch.DataSource = dt;
            }

            dgv_frmvch_dsvch.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            dgv_frmvch_dsvch.ReadOnly = true;    // Không cho sửa nội dung
            dgv_frmvch_dsvch.AllowUserToDeleteRows = false;  // Không cho xóa dòng
            dgv_frmvch_dsvch.MultiSelect = false;    // Chỉ chọn 1 dòng tại 1 thời điểm
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txt_frmvch_tk.Text;
            LoadVoucherList(keyword);
        }

        private void dgv_frmvch_dsvch_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_frmvch_dsvch.Rows[e.RowIndex];
                txt_frmvch_ma.Text = row.Cells["Ma"].Value.ToString();
                txt_frmvch_ten.Text = row.Cells["TenVoucher"].Value.ToString();
                txt_frmvch_gt.Text = row.Cells["GiaTri"].Value.ToString();
                txt_frmvch_dktt.Text = row.Cells["DieuKienToiThieu"].Value.ToString();
                txt_frmvch_slsd.Text = row.Cells["SoLanSuDung"].Value.ToString();
                dtp_frmvch_nbd.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
                dtp_frmvch_nkt.Value = Convert.ToDateTime(row.Cells["NgayHetHan"].Value);
            }
        }

        private void button1_Click(object sender, EventArgs e) // them
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Voucher (Ma, TenVoucher, GiaTri, DieuKienToiThieu, NgayBatDau, NgayHetHan, SoLanSuDung)
                                 VALUES (@Ma, @Ten, @GiaTri, @DieuKien, @BatDau, @KetThuc, @SoLan)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", txt_frmvch_ma.Text);
                cmd.Parameters.AddWithValue("@Ten", txt_frmvch_ten.Text);
                cmd.Parameters.AddWithValue("@GiaTri", Convert.ToDecimal(txt_frmvch_gt.Text));
                cmd.Parameters.AddWithValue("@DieuKien", Convert.ToDecimal(txt_frmvch_dktt.Text));
                cmd.Parameters.AddWithValue("@BatDau", dtp_frmvch_nbd.Value);
                cmd.Parameters.AddWithValue("@KetThuc", dtp_frmvch_nkt.Value);
                cmd.Parameters.AddWithValue("@SoLan", Convert.ToInt32(txt_frmvch_slsd.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadVoucherList();
            MessageBox.Show("Thêm voucher thành công!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string ma = txt_frmvch_ma.Text;
            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng nhập mã voucher cần xóa.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Voucher WHERE Ma = @Ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", ma);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                    MessageBox.Show("Xóa thành công!");
                else
                    MessageBox.Show("Không tìm thấy mã voucher.");

                LoadVoucherList();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadVoucherList();
            txt_frmvch_ma.Text = "";
            txt_frmvch_ten.Text = "";
            txt_frmvch_gt.Text = "";
            txt_frmvch_dktt.Text = "";
            txt_frmvch_slsd.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string keyword = txt_frmvch_tk.Text;
            LoadVoucherList(keyword);
        }
    }
}
