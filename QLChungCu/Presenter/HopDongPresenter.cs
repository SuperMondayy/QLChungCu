using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLChungCu.Model;
using QLChungCu.View;
using static QLChungCu.Model.HopDong;

namespace QLChungCu.Presenter
{
    internal class HopDongPresenter
    {
        private readonly IHopDongView _view;
        private readonly QLPhongTroContext _context;

        public HopDongPresenter(IHopDongView view, QLPhongTroContext context)
        {
            _view = view;
            _context = context;
        }
        public void LoadAll()
        {
            LoadKhachList();
            LoadPhongList(onlyAvailable: true);
            LoadHopDongList();
        }
        public void LoadKhachList()
        {
            var list = _context.KhachThues
                .Select(k => new HopDong.LookupItem
                {
                    Id = k.MaKhach, // sửa theo PK thật của KhachThue
                    Name = k.TenKhach
                })
                .ToList();

            _view.SetKhachList(list);
        }

        public void LoadPhongList(bool onlyAvailable)
        {
            var query = _context.Phongs.AsQueryable();
            if (onlyAvailable)
                query = query.Where(p => p.TinhTrang == false);

            var list = query.Select(p => new HopDong.LookupItem
            {
                Id = p.ID,
                Name = p.MaPhong
            }).ToList();

            _view.SetPhongList(list);
        }
        public void LoadHopDongList()
        {
            var list = _context.HopDongs
                .Select(h => new HopDong.HopDongViewModel
                {
                    HopDongId = h.HopDongID,
                    TenKhach = h.KhachThue.TenKhach,
                    MaPhong = h.Phong.MaPhong,
                    NgayBatDau = h.NgayBatDau,
                    NgayKetThuc = h.NgayKetThuc,
                    TrangThai = h.TrangThai
                })
                .ToList();

            _view.SetHopDongList(list);
        }
        public void TaoHopDong()
        {
            // validate dữ liệu
            if (_view.KhachID <= 0)
            {
                _view.ShowMessage("Vui lòng chọn khách thuê.");
                return;
            }
            if (_view.PhongID <= 0)
            {
                _view.ShowMessage("Vui lòng chọn phòng.");
                return;
            }
            if (_view.NgayKetThuc != null && _view.NgayBatDau > _view.NgayKetThuc)
            {
                _view.ShowMessage("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
                return;
            }

            // kiểm tra phòng có đang thuê không
            bool daCoHD = _context.HopDongs.Any(h => h.PhongId == _view.PhongID && h.TrangThai == false);
            if (daCoHD)
            {
                _view.ShowMessage("Phòng này đang có hợp đồng chưa kết thúc.");
                return;
            }

            var phong = _context.Phongs.Find(_view.PhongID);
            if (phong == null)
            {
                _view.ShowMessage("Không tìm thấy phòng.");
                return;
            }

            var hopDong = new HopDong
            {
                KhachThueId = _view.KhachID,
                PhongId = _view.PhongID,
                NgayBatDau = _view.NgayBatDau,
                NgayKetThuc = _view.NgayKetThuc,
                TrangThai = true
            };

            phong.TinhTrang = true;
            _context.HopDongs.Add(hopDong);
            _context.SaveChanges();

            _view.ShowMessage("Tạo hợp đồng thành công.");
            LoadPhongList(true);
            LoadHopDongList();
        }
        public void KetThucHopDong(int hopDongId)
        {
            var hd = _context.HopDongs.Find(hopDongId);
            if (hd == null)
            {
                _view.ShowMessage("Không tìm thấy hợp đồng.");
                return;
            }

            if (hd.TrangThai == false)
            {
                _view.ShowMessage("Hợp đồng này đã kết thúc trước đó.");
                return;
            }

            hd.TrangThai = true;
            hd.NgayKetThuc = DateTime.Now;
            

            var phong = _context.Phongs.Find(hd.PhongId);
            if (phong != null)
                phong.TinhTrang = false;
            hd.TrangThai = false;
            _context.SaveChanges();
            _view.ShowMessage("Đã kết thúc hợp đồng.");
            LoadPhongList(true);
            LoadHopDongList();
        }
        public void XoaHopDong(int hopDongId)
        {
            var hd = _context.HopDongs.Find(hopDongId);
            if (hd == null)
            {
                _view.ShowMessage("Không tìm thấy hợp đồng.");
                return;
            }

            if (!hd.TrangThai)
            {
                var phong = _context.Phongs.Find(hd.PhongId);
                if (phong != null)
                    phong.TinhTrang = false;
            }

            _context.HopDongs.Remove(hd);
            _context.SaveChanges();

            _view.ShowMessage("Xóa hợp đồng thành công.");
            LoadPhongList(true);
            LoadHopDongList();
        }
        public void TimKiemHopDong()
        {
            var keyword = _view.TimKiem?.Trim().ToLower();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadHopDongList();
                return;
            }

            var result = _context.HopDongs
                .Where(h =>
                    h.KhachThue.TenKhach.ToLower().Contains(keyword) ||
                    h.Phong.MaPhong.ToLower().Contains(keyword)
                )
                .Select(h => new HopDong.HopDongViewModel
                {
                    HopDongId = h.HopDongID,
                    TenKhach = h.KhachThue.TenKhach,
                    MaPhong = h.Phong.MaPhong,
                    NgayBatDau = h.NgayBatDau,
                    NgayKetThuc = h.NgayKetThuc,
                    TrangThai = h.TrangThai
                })
                .ToList();

            _view.SetHopDongList(result);
            if (!result.Any())
                _view.ShowMessage("Không tìm thấy hợp đồng nào.");
        }
        public void SuaHopDong(int hopDongId)
        {
            var hd = _context.HopDongs.Find(hopDongId);
            if (hd == null)
            {
                _view.ShowMessage("Không tìm thấy hợp đồng.");
                return;
            }

            if (_view.NgayKetThuc != null && _view.NgayBatDau > _view.NgayKetThuc)
            {
                _view.ShowMessage("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
                return;
            }

            hd.KhachThueId = _view.KhachID;
            hd.PhongId = _view.PhongID;
            hd.NgayBatDau = _view.NgayBatDau;
            hd.NgayKetThuc = _view.NgayKetThuc;
            hd.TrangThai = _view.NgayKetThuc != null;

            _context.SaveChanges();
            _view.ShowMessage("Cập nhật hợp đồng thành công.");
            LoadHopDongList();
        }

    }
}
