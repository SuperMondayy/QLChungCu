using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLChungCu.Model
{
    public class HopDong
    {
        [Key]
        public int HopDongID { get; set; }

        public int KhachThueId { get; set; }
        public KhachThue KhachThue { get; set; }
        public int PhongId { get; set; }
        public Phong Phong { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public bool TrangThai { get; set; } = false;
        public class LookupItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
        public class HopDongViewModel
        {
            public int HopDongId { get; set; }
            public string TenKhach { get; set; }
            public string MaPhong { get; set; }
            public DateTime NgayBatDau { get; set; }
            public DateTime? NgayKetThuc { get; set; }
            public bool TrangThai { get; set; }
        }
    }
}
