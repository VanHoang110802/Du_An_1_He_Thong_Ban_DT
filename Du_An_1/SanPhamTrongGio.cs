using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Du_An_1
{
    public class SanPhamTrongGio
    {
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuong { get; set; }
        public int GiaLucMua { get; set; }
        public int ThanhTien => SoLuong * GiaLucMua;
    }
}
