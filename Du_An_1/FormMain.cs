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
    public partial class FormMain : Form
    {
        string tenDangNhap;
        string loaiNguoiDung;


        public FormMain()
        {
            InitializeComponent();
        }

        public FormMain(int taiKhoanId, string ten, string quyen)
        {
            InitializeComponent();
            tenDangNhap = ten;
            loaiNguoiDung = quyen;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            PhanQuyenMenu(loaiNguoiDung);
        }

        void PhanQuyenMenu(string vaiTro)
        {
            sm_frmMain_dh_dh.Visible = false;
            sm_frmMain_dh_xdh.Visible = false;
            sm_frmMain_dh_ddh.Visible = false;
            sm_frmMain_qlht_qlsp.Visible = false;
            sm_frmMain_qlht_qltk.Visible = false;
            sm_frmMain_qlht_qlvch.Visible = false;
            sm_frmMain_qlht_tk.Visible = false;
            sm_frmMain_qlht_dx.Visible = true;

            switch (vaiTro)
            {
                case "KhachHang":
                    sm_frmMain_dh_dh.Visible = true;
                    sm_frmMain_dh_xdh.Visible = true;
                    break;

                case "NhanVien":
                    sm_frmMain_dh_dh.Visible = true;
                    sm_frmMain_dh_xdh.Visible = true;
                    sm_frmMain_dh_ddh.Visible = true;
                    break;

                case "Admin":
                    sm_frmMain_dh_dh.Visible = true;
                    sm_frmMain_dh_xdh.Visible = true;
                    sm_frmMain_dh_ddh.Visible = true;
                    sm_frmMain_qlht_qlsp.Visible = true;
                    sm_frmMain_qlht_qltk.Visible = true;
                    sm_frmMain_qlht_qlvch.Visible = true;
                    sm_frmMain_qlht_tk.Visible = true;
                    break;
            }
        }

        private void sm_frmMain_qlht_dx_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sm_frmMain_tc_Click(object sender, EventArgs e)
        {
            
        }

        private void sm_frmMain_dh_dh_Click(object sender, EventArgs e)
        {
            FormDatHang frmDatHang = new FormDatHang();
            this.Hide();
            frmDatHang.ShowDialog();
            this.Show();
        }

        private void sm_frmMain_dh_xdh_Click(object sender, EventArgs e)
        {
            FormXemDonHang frmXemDonHang = new FormXemDonHang();
            this.Hide();
            frmXemDonHang.ShowDialog();
            this.Show();
        }

        private void sm_frmMain_dh_ddh_Click(object sender, EventArgs e)
        {
            FormDuyetDonHang frmDuyetDonHang = new FormDuyetDonHang();
            this.Hide();
            frmDuyetDonHang.ShowDialog();
            this.Show();
        }

        private void sm_frmMain_qlht_qlsp_Click(object sender, EventArgs e)
        {
            FormQLSP frmQLSP = new FormQLSP();
            this.Hide();
            frmQLSP.ShowDialog();
            this.Show();
        }

        private void sm_frmMain_qlht_qltk_Click(object sender, EventArgs e)
        {
            FormQLTK frmQLTK = new FormQLTK();
            this.Hide();
            frmQLTK.ShowDialog();
            this.Show();
        }

        private void sm_frmMain_qlht_qlvch_Click(object sender, EventArgs e)
        {
            FormVoucher frmVoucher = new FormVoucher();
            this.Hide();
            frmVoucher.ShowDialog();
            this.Show();
        }

        private void sm_frmMain_qlht_tk_Click(object sender, EventArgs e)
        {
            FormThongKe frmThongKe = new FormThongKe();
            this.Hide();
            frmThongKe.ShowDialog();
            this.Show();
        }
    }
}
