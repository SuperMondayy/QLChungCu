using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLChungCu.Model;

namespace QLChungCu.View
{
    internal interface IPhongView
    {
        string TimKiem { get; }
        string MaPhong { get; set; }
        string LoaiPhong { get; set; }
        string TinhTrang { get; set; } // "Trống" hoặc "Đã thuê"
        string Gia { get; set; }

        void SetPhongList(List<Phong> phongList);
        void ShowMessage(string message);
    }
}
