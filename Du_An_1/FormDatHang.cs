using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Du_An_1
{
    public partial class FormDatHang : Form
    {
        string connectionString = @"Data Source=MAY-08\SQLEXPRESS;Initial Catalog=PhoneShopDB;Trusted_Connection=True;";

        private string loaiNguoiDung = "KhachHang"; // hoặc "Admin", "NhanVien", v.v.
        List<SanPhamTrongGio> gioHang = new List<SanPhamTrongGio>();
        private int currentUserId = Session.TaiKhoanId;
        private int tongtientc = 0;
        string maVoucherDaApDung = ""; // Mã voucher đã áp dụng

        public FormDatHang()
        {
            InitializeComponent();
        }

        private void FormDatHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            // Cấu hình hiển thị
            dgv_frm2_sp.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            dgv_frm2_sp.ReadOnly = true;    // Không cho sửa nội dung
            dgv_frm2_sp.AllowUserToDeleteRows = false;  // Không cho xóa dòng
            dgv_frm2_sp.MultiSelect = false;    // Chỉ chọn 1 dòng tại 1 thời điểm

            dgv_frm2_gh.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng
            dgv_frm2_gh.ReadOnly = true; // Không cho sửa nội dung
            dgv_frm2_gh.AllowUserToDeleteRows = false; // Không cho xóa dòng
            dgv_frm2_gh.MultiSelect = false; // Chỉ chọn 1 dòng tại 1 thời điểm

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM SanPham";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                // Hiển thị dữ liệu lên DataGridView
                dgv_frm2_sp.DataSource = dataTable;
            }
            dgv_frm2_sp.Columns["SanPhamId"].Visible = false;
        }


        // nut them vao gio hang

        private void button1_Click(object sender, EventArgs e)
        {
            if (Session.LoaiNguoiDung != "KhachHang")
            {
                MessageBox.Show("Chỉ khách hàng mới được thêm sản phẩm vào giỏ hàng.");
                return;
            }

            if (dgv_frm2_sp.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm.");
                return;
            }

            DataGridViewRow selectedRow = dgv_frm2_sp.SelectedRows[0];
            int sanPhamId = Convert.ToInt32(selectedRow.Cells["SanPhamId"].Value);
            int soLuongTon = Convert.ToInt32(selectedRow.Cells["SoLuongTon"].Value);
            string tenSanPham = Convert.ToString(selectedRow.Cells["TenSanPham"].Value);
            int gia = Convert.ToInt32(selectedRow.Cells["Gia"].Value);
            int soLuong = (int)nudSoLuong.Value;

            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.");
                return;
            }

            if (soLuong > soLuongTon)
            {
                MessageBox.Show("Số lượng vượt quá tồn kho.");
                return;
            }

            int giaSanPham = 0;
            int thanhTien = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Lấy giá sản phẩm
                string giaQuery = "SELECT Gia FROM SanPham WHERE SanPhamId = @SanPhamId";
                using (SqlCommand cmdGia = new SqlCommand(giaQuery, connection))
                {
                    cmdGia.Parameters.AddWithValue("@SanPhamId", sanPhamId);
                    var result = cmdGia.ExecuteScalar();
                    if (result != null)
                        giaSanPham = Convert.ToInt32(result);
                }

                thanhTien = giaSanPham * soLuong;

                // Kiểm tra sản phẩm đã có trong giỏ chưa
                string checkQuery = "SELECT COUNT(*) FROM GioHang WHERE TaiKhoanId = @TaiKhoanId AND SanPhamId = @SanPhamId";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@TaiKhoanId", currentUserId);
                    checkCmd.Parameters.AddWithValue("@SanPhamId", sanPhamId);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        // Nếu đã có → cập nhật số lượng
                        string updateQuery = "UPDATE GioHang SET SoLuong = SoLuong + @SoLuong WHERE TaiKhoanId = @TaiKhoanId AND SanPhamId = @SanPhamId";
                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, connection))
                        {
                            updateCmd.Parameters.AddWithValue("@SoLuong", soLuong);
                            updateCmd.Parameters.AddWithValue("@TaiKhoanId", currentUserId);
                            updateCmd.Parameters.AddWithValue("@SanPhamId", sanPhamId);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Nếu chưa có → thêm mới
                        string insertQuery = "INSERT INTO GioHang (TaiKhoanId, SanPhamId, SoLuong) VALUES (@TaiKhoanId, @SanPhamId, @SoLuong)";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                        {
                            insertCmd.Parameters.AddWithValue("@TaiKhoanId", currentUserId);
                            insertCmd.Parameters.AddWithValue("@SanPhamId", sanPhamId);
                            insertCmd.Parameters.AddWithValue("@SoLuong", soLuong);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }

                // Cập nhật tồn kho
                string updateTonKhoQuery = "UPDATE SanPham SET SoLuongTon = SoLuongTon - @SoLuong WHERE SanPhamId = @SanPhamId";
                using (SqlCommand cmdUpdate = new SqlCommand(updateTonKhoQuery, connection))
                {
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdUpdate.Parameters.AddWithValue("@SanPhamId", sanPhamId);
                    cmdUpdate.ExecuteNonQuery();
                }
            }

            CapNhatTongTien();

            // Gọi hàm thêm vào giỏ
            ThemVaoGio(sanPhamId, tenSanPham, gia, soLuong);
        }

        private void CapNhatTongTien()
        {
            int tongTien = gioHang.Sum(sp => sp.ThanhTien);

            tongtientc = tongTien;
            lbl_frm2_sott.Text = $"{tongtientc}";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_frm1_gttk_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_frm1_gttk.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT SanPhamId, TenSanPham, Hang, BoNho, Gia, SoLuongTon
                                FROM SanPham
                                WHERE TenSanPham LIKE @TuKhoa OR Hang LIKE @TuKhoa";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgv_frm2_sp.DataSource = dt;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgv_frm2_gh.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.");
                return;
            }

            DataGridViewRow selectedRow = dgv_frm2_gh.SelectedRows[0];
            int sanPhamId = Convert.ToInt32(selectedRow.Cells["SanPhamId"].Value);
            int soLuong = Convert.ToInt32(selectedRow.Cells["SoLuong"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Xóa khỏi giỏ hàng theo TaiKhoanId và SanPhamId
                string deleteQuery = "DELETE FROM GioHang WHERE TaiKhoanId = @TaiKhoanId AND SanPhamId = @SanPhamId";
                using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@TaiKhoanId", currentUserId);
                    cmd.Parameters.AddWithValue("@SanPhamId", sanPhamId);
                    cmd.ExecuteNonQuery();
                }

                // Cập nhật lại tồn kho
                string updateTonKhoQuery = "UPDATE SanPham SET SoLuongTon = SoLuongTon + @SoLuong WHERE SanPhamId = @SanPhamId";
                using (SqlCommand cmd = new SqlCommand(updateTonKhoQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmd.Parameters.AddWithValue("@SanPhamId", sanPhamId);
                    cmd.ExecuteNonQuery();
                }
            }

            // Xóa khỏi danh sách trong bộ nhớ
            var spCanXoa = gioHang.FirstOrDefault(sp => sp.SanPhamId == sanPhamId);
            if (spCanXoa != null)
            {
                gioHang.Remove(spCanXoa);
            }

            MessageBox.Show("Đã xóa khỏi giỏ hàng!");

            CapNhatGioHang();
            CapNhatTongTien();
        }

        private void ThanhToan()
        {
            if (gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            int tongTien = gioHang.Sum(sp => sp.ThanhTien);
            int tongThanhToan = tongTien;
            string maVoucher = txt_frm2_vch.Text.Trim();
            int taiKhoanId = currentUserId; // bạn cần truyền đúng ID người dùng hiện tại
            int tienKhachTra = Convert.ToInt32(txt_frm2_khachtra.Text);

            if (tienKhachTra < tongThanhToan)
            {
                MessageBox.Show("Số tiền khách đưa không đủ để thanh toán đơn hàng.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Xử lý voucher nếu có
                    if (!string.IsNullOrEmpty(maVoucher))
                    {
                        string queryVoucher = @"
                    SELECT * FROM Voucher 
                    WHERE Ma = @Ma AND TrangThai = 1 
                    AND NgayBatDau <= GETDATE() AND NgayHetHan >= GETDATE()";
                        SqlCommand cmdVoucher = new SqlCommand(queryVoucher, conn, transaction);
                        cmdVoucher.Parameters.AddWithValue("@Ma", maVoucher);
                        SqlDataReader reader = cmdVoucher.ExecuteReader();

                        if (reader.Read())
                        {
                            int dieuKien = Convert.ToInt32(reader["DieuKienToiThieu"]);
                            int daSuDung = Convert.ToInt32(reader["SoLanDaSuDung"]);
                            int toiDa = Convert.ToInt32(reader["SoLanSuDung"]);
                            string loai = reader["LoaiGiamGia"].ToString();
                            int giaTri = Convert.ToInt32(reader["GiaTri"]);

                            reader.Close();

                            if (tongTien >= dieuKien && daSuDung < toiDa)
                            {
                                if (loai == "PhanTram")
                                {
                                    tongThanhToan = tongTien * (1 - giaTri / 100);
                                    
                                }
                                else if (loai == "TienMat")
                                {
                                    tongThanhToan = Math.Max(tongTien - giaTri, 0); 
                                }

                                // Cập nhật số lần sử dụng
                                string updateVoucher = "UPDATE Voucher SET SoLanDaSuDung = SoLanDaSuDung + 1 WHERE Ma = @Ma";
                                SqlCommand cmdUpdate = new SqlCommand(updateVoucher, conn, transaction);
                                cmdUpdate.Parameters.AddWithValue("@Ma", maVoucher);
                                cmdUpdate.ExecuteNonQuery();

                                // Ghi nhận sử dụng
                                string insertSuDung = "INSERT INTO SuDungVoucher (TaiKhoanId, MaVoucher) VALUES (@TaiKhoanId, @Ma)";
                                SqlCommand cmdSuDung = new SqlCommand(insertSuDung, conn, transaction);
                                cmdSuDung.Parameters.AddWithValue("@TaiKhoanId", taiKhoanId);
                                cmdSuDung.Parameters.AddWithValue("@Ma", maVoucher);
                                cmdSuDung.ExecuteNonQuery();
                            }
                            else
                            {
                                MessageBox.Show("Mã giảm giá không hợp lệ hoặc đã hết lượt.");
                                transaction.Rollback();
                                return;
                            }
                        }
                        else
                        {
                            reader.Close();
                            MessageBox.Show("Mã giảm giá không tồn tại hoặc đã hết hạn.");
                            transaction.Rollback();
                            return;
                        }
                    }

                    // Tạo đơn hàng
                    string insertDonHang = @"
                INSERT INTO DonHang (TaiKhoanId, NgayDat, TongTien) 
                OUTPUT INSERTED.DonHangId 
                VALUES (@TaiKhoanId, GETDATE(), @TongTien)";
                    SqlCommand cmdDonHang = new SqlCommand(insertDonHang, conn, transaction);
                    cmdDonHang.Parameters.AddWithValue("@TaiKhoanId", taiKhoanId);
                    cmdDonHang.Parameters.AddWithValue("@TongTien", tongThanhToan);
                    int donHangId = (int)cmdDonHang.ExecuteScalar();

                    // Thêm chi tiết đơn hàng
                    foreach (var sp in gioHang)
                    {
                        string insertCT = @"
                    INSERT INTO ChiTietDonHang (DonHangId, SanPhamId, SoLuong, GiaLucMua) 
                    VALUES (@DonHangId, @SanPhamId, @SoLuong, @Gia)";
                        SqlCommand cmdCT = new SqlCommand(insertCT, conn, transaction);
                        cmdCT.Parameters.AddWithValue("@DonHangId", donHangId);
                        cmdCT.Parameters.AddWithValue("@SanPhamId", sp.SanPhamId);
                        cmdCT.Parameters.AddWithValue("@SoLuong", sp.SoLuong);
                        cmdCT.Parameters.AddWithValue("@Gia", sp.GiaLucMua);
                        cmdCT.ExecuteNonQuery();
                    }

                    // Xóa giỏ hàng
                    string deleteGio = "DELETE FROM GioHang WHERE TaiKhoanId = @TaiKhoanId";
                    SqlCommand cmdDel = new SqlCommand(deleteGio, conn, transaction);
                    cmdDel.Parameters.AddWithValue("@TaiKhoanId", taiKhoanId);
                    cmdDel.ExecuteNonQuery();

                    transaction.Commit();
                    gioHang.Clear();
                    CapNhatGioHang();
                    MessageBox.Show("Thanh toán thành công!");


                    int tienThua = tienKhachTra - tongThanhToan;
                    lbl_frm2_sottt.Text = tienThua.ToString("N0");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi thanh toán: " + ex.Message);
                }
            }
        }


        private void ThemVaoGio(int sanPhamId, string tenSanPham, int gia, int soLuong)
        {
            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var spTonTai = gioHang.FirstOrDefault(sp => sp.SanPhamId == sanPhamId);

            if (spTonTai != null)
            {
                // Nếu có rồi → cộng thêm số lượng
                spTonTai.SoLuong += soLuong;
            }
            else
            {
                // Nếu chưa có → thêm mới
                gioHang.Add(new SanPhamTrongGio
                {
                    SanPhamId = sanPhamId,
                    TenSanPham = tenSanPham,
                    GiaLucMua = (int)gia,
                    SoLuong = soLuong
                });
            }

            CapNhatGioHang(); // Cập nhật giao diện
        }

        private void CapNhatGioHang()
        {
            dgv_frm2_gh.DataSource = null;
            dgv_frm2_gh.DataSource = gioHang;

            int tongTien = gioHang.Sum(sp => sp.ThanhTien);
            lbl_frm2_sott.Text = $"{tongTien}";
        }


        private void btn_frm2_tt_Click(object sender, EventArgs e)
        {
            ThanhToan();
        }


        private void button2_Click(object sender, EventArgs e) // ma giam gia
        {
            string maVoucher = txt_frm2_vch.Text.Trim();
            int tongTien = Convert.ToInt32(lbl_frm2_sott.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Kiểm tra tài khoản đã dùng mã này chưa
                string checkUsedQuery = @"
            SELECT COUNT(*) FROM SuDungVoucher 
            WHERE TaiKhoanId = @tkId AND MaVoucher = @ma";

                using (SqlCommand checkCmd = new SqlCommand(checkUsedQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@tkId", currentUserId);
                    checkCmd.Parameters.AddWithValue("@ma", maVoucher);

                    object result = checkCmd.ExecuteScalar();
                    int daDung = Convert.ToInt32(result ?? 0);

                    if (daDung > 0)
                    {
                        MessageBox.Show("Bạn đã sử dụng mã giảm giá này rồi.");
                        return;
                    }
                }

                // Truy vấn thông tin mã giảm giá
                string query = @"
            SELECT LoaiGiamGia, GiaTri, DieuKienToiThieu, NgayBatDau, NgayHetHan, 
                   SoLanSuDung, SoLanDaSuDung, TrangThai 
            FROM Voucher 
            WHERE Ma = @ma";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ma", maVoucher);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Mã giảm giá không tồn tại.");
                            return;
                        }

                        string loai = reader.GetString(reader.GetOrdinal("LoaiGiamGia"));
                        int giaTri = reader.GetInt32(reader.GetOrdinal("GiaTri"));
                        int dieuKien = reader.GetInt32(reader.GetOrdinal("DieuKienToiThieu"));
                        DateTime ngayBatDau = reader.GetDateTime(reader.GetOrdinal("NgayBatDau"));
                        DateTime ngayHetHan = reader.GetDateTime(reader.GetOrdinal("NgayHetHan"));
                        int soLanSuDung = reader.GetInt32(reader.GetOrdinal("SoLanSuDung"));
                        int soLanDaSuDung = reader.GetInt32(reader.GetOrdinal("SoLanDaSuDung"));
                        bool trangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));

                        DateTime now = DateTime.Now;

                        // Kiểm tra điều kiện hợp lệ
                        if (!trangThai || now < ngayBatDau || now > ngayHetHan)
                        {
                            MessageBox.Show("Mã giảm giá đã hết hạn hoặc không còn hiệu lực.");
                            return;
                        }

                        if (soLanDaSuDung >= soLanSuDung)
                        {
                            MessageBox.Show("Mã giảm giá đã được sử dụng hết.");
                            return;
                        }

                        if (tongTien < dieuKien)
                        {
                            MessageBox.Show("Đơn hàng chưa đủ điều kiện để áp dụng mã.");
                            return;
                        }

                        // Tính tiền giảm
                        int tienGiam = 0;

                        if (loai == "PhanTram")
                            tienGiam = tongTien * giaTri / 100;
                        else if (loai == "TienMat")
                            tienGiam = giaTri;

                        if (tienGiam > tongTien) tienGiam = tongTien;

                        int tongSauGiam = tongTien - tienGiam;

                        // Cập nhật giao diện và biến tổng tiền
                        lbl_frm2_sogg.Text = tienGiam.ToString("N0");
                        lbl_frm2_ttsg.Text = tongSauGiam.ToString("N0");
                        tongtientc = tongSauGiam;

                        maVoucherDaApDung = maVoucher;
                        MessageBox.Show("Áp dụng mã thành công!");
                    }
                }
            }
        }
    }
}
