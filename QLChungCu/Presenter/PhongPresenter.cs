using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLChungCu.Model;
using QLChungCu.View;

namespace QLChungCu.Presenter
{
    internal class PhongPresenter
    {
        private readonly IPhongView _view;
        private readonly QLPhongTroContext _context;

        public PhongPresenter(IPhongView view, QLPhongTroContext context)
        {
            _view = view;
            _context = context;
        }
        public void LoadPhong()
        {
            var list = _context.Phongs.ToList();
            _view.SetPhongList(list);

        }
        public void TimKiemPhong()
        {
            string keyword = _view.TimKiem?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadPhong();
                return;
            }

            var result = _context.Phongs
                .Where(p =>
                    p.MaPhong.ToLower().Contains(keyword) ||
                    (p.TinhTrang ? "Đã thuê" : "Trống").Contains(keyword))
                .ToList();

            _view.SetPhongList(result);

            if (result.Count == 0)
                _view.ShowMessage("Không tìm thấy phòng nào phù hợp!");
        }
        private bool ValidateInput(out double gia)
        {
            gia = 0;

            if (string.IsNullOrWhiteSpace(_view.MaPhong))
            {
                _view.ShowMessage("Mã phòng không được để trống!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(_view.LoaiPhong))
            {
                _view.ShowMessage("Loại phòng không được để trống!");
                return false;
            }

            if (!double.TryParse(_view.Gia, out gia) || gia <= 0)
            {
                _view.ShowMessage("Giá phòng phải là số dương!");
                return false;
            }

            if (_view.TinhTrang != "Trống" && _view.TinhTrang != "Đã thuê")
            {
                _view.ShowMessage("Tình trạng phòng không hợp lệ!");
                return false;
            }

            return true;
        }
        public void ThemPhong()
        {
            if (!ValidateInput(out double gia)) return;

            var phong = new Phong
            {
                MaPhong = _view.MaPhong,
                LoaiPhong = _view.LoaiPhong,
                TinhTrang = _view.TinhTrang == "Đã thuê",
                Gia = gia
            };

            _context.Phongs.Add(phong);
            _context.SaveChanges();

            LoadPhong();
            _view.ShowMessage("Thêm phòng thành công!");
        }
        public void SuaPhong(int id)
        {
            var phong = _context.Phongs.FirstOrDefault(p => p.ID == id);
            if (phong == null)
            {
                _view.ShowMessage("Không tìm thấy phòng để sửa!");
                return;
            }

            if (!ValidateInput(out double gia)) return;

            phong.MaPhong = _view.MaPhong;
            phong.LoaiPhong = _view.LoaiPhong;
            phong.TinhTrang = _view.TinhTrang == "Đã thuê";
            phong.Gia = gia;

            _context.SaveChanges();

            LoadPhong();
            _view.ShowMessage("Sửa phòng thành công!");
        }
        public void XoaPhong(int id)
        {
            var phong = _context.Phongs.FirstOrDefault(p => p.ID == id);
            if (phong == null)
            {
                _view.ShowMessage("Không tìm thấy phòng để xóa!");
                return;
            }

            _context.Phongs.Remove(phong);
            _context.SaveChanges();

            LoadPhong();
            _view.ShowMessage("Xóa phòng thành công!");
        }
    }
}
