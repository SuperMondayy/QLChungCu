using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLChungCu.Model
{
    public class Phong
    {
        [Key]
        public int ID { get; set; }
        public string MaPhong { get; set; }
        public string LoaiPhong { get; set; }
        public bool TinhTrang { get; set; }
        public double Gia { get; set; }
    }
}
