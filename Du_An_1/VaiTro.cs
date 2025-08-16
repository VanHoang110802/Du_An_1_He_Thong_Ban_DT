using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Du_An_1
{
    public class VaiTro
    {
        public string Text { get; set; }   // Hiển thị trên ComboBox
        public string Value { get; set; }  // Dùng để so sánh với DB

        public override string ToString()
        {
            return Text;
        }
    }
}
