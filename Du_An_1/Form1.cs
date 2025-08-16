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
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=MAY-08\SQLEXPRESS;Initial Catalog=PhoneShopDB;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txt_frm1_mk.PasswordChar = '*';
            cbb_frm1_lc.Items.Add(new VaiTro { Text = "Khách hàng", Value = "KhachHang" });
            cbb_frm1_lc.Items.Add(new VaiTro { Text = "Nhân viên", Value = "NhanVien" });
            cbb_frm1_lc.Items.Add(new VaiTro { Text = "Quản lý", Value = "Admin" });
            cbb_frm1_lc.SelectedIndex = 0; // Mặc định là Khách
            cbb_frm1_lc.DropDownStyle = ComboBoxStyle.DropDownList; // không cho sửa
        }

        // Xử lý khi nhấn nút đăng nhập
        private void button1_Click(object sender, EventArgs e)
        {
            string ten = txt_frm1_tk.Text.Trim();
            string mk = txt_frm1_mk.Text.Trim();

            var selected = (VaiTro)cbb_frm1_lc.SelectedItem;
            string vaitroChon = selected.Value;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT TaiKhoanId, LoaiNguoiDung, TinhTrang 
                    FROM TaiKhoan 
                    WHERE TenDangNhap = @ten AND MatKhau = @mk";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@mk", mk);

                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu.");
                }
                else
                {
                    reader.Read();
                    int taiKhoanId = reader.GetInt32(0);
                    string vaitroThucTe = reader.GetString(1);
                    string tinhTrang = reader.GetString(2);

                    if (tinhTrang != "Đang hoạt động")
                    {
                        MessageBox.Show("Tài khoản đã bị khóa hoặc ngưng hoạt động.");
                        return;
                    }

                    if (vaitroThucTe != vaitroChon)
                    {
                        MessageBox.Show($"Tài khoản này không thuộc vai trò '{selected.Text}' đang chọn!");
                    }
                    else
                    {
                        Session.TaiKhoanId = taiKhoanId;
                        Session.TenDangNhap = ten;
                        Session.LoaiNguoiDung = vaitroThucTe;

                        FormMain frmMain = new FormMain(taiKhoanId, ten, vaitroThucTe);
                        this.Hide();
                        frmMain.ShowDialog();
                        this.Show();
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // chuyển đổi từ ẩn mật khẩu sang hiện
        private void ckb_frm1_htmk_CheckedChanged(object sender, EventArgs e)
        {
            txt_frm1_mk.PasswordChar = ckb_frm1_htmk.Checked ? '\0' : '*';
        }

        private void cbb_frm1_lc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // Chặn ký tự không hợp lệ cho tài khoản
        // char.IsControl là một hàm dùng để kiểm tra xem một ký tự có phải là ký tự điều khiển
        // char.IsLetterOrDigit là một hàm dùng để xác định xem một ký tự có phải là chữ cái hoặc chữ số hay không
        private void txt_frm1_tk_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Chặn ký tự không hợp lệ
            }
        }

        // Chặn ký tự không hợp lệ cho mật khẩu, chỉ được phép có kí tự '@, _'
        private void txt_frm1_mk_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (!char.IsLetterOrDigit(c) && c != '@' && c != '_' && !char.IsControl(c))
            {
                e.Handled = true;
            }
        }
    }
}
