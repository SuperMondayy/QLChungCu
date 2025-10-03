using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLChungCu.Model
{
    public class KhachThue
    {
        //thuộc tính
        [Key]
        public int MaKhach { get; set; }
        public string TenKhach { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }

        //CRUI phương thức
       /* public void ThemTTKhach(KhachThue khach) { }
        public void SuaTTKhach(KhachThue khach) { }
        public void XoaTTKhach(int maKhach) { }
        public List<KhachThue> TimKiem (string keyword) { return new List<KhachThue>(); }
       */

    }
}
