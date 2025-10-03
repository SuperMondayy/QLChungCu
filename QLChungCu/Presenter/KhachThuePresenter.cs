using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLChungCu.Model;
using QLChungCu.View;

namespace QLChungCu.Presenter
{
    internal class KhachThuePresenter
    {
        private readonly IKhachThueView _view;
        private readonly QLPhongTroContext _context;

        public KhachThuePresenter(IKhachThueView view, QLPhongTroContext context)
        {
            _view = view;
            _context = context;
        }
        public void LoadKhachThue(string keyword ="")
        {
            var query = _context.KhachThues.AsQueryable();
            
              if (!string.IsNullOrEmpty(keyword)){
                query = query.Where(k => k.TenKhach.Contains(keyword));
              }
            _view.SetKhachThueList(query.ToList());
        }
        public void ThemKhach()
        {
            var khach = new KhachThue
            {
                TenKhach = _view.TenKhach,
                SoDienThoai = _view.SoDienThoai,
                DiaChi = _view.DiaChi,
            };
            _context.KhachThues.Add(khach);
            _context.SaveChanges();
            _view.ShowMessage("Thêm thành công");
            LoadKhachThue();
        }
        public void SuaKhach()
        {
            var khach = _context.KhachThues.Find(_view.SelectedKhachId);//chưa tạo selected setid ở form
            if (khach != null)
            {
                khach.TenKhach = _view.TenKhach;
                khach.SoDienThoai = _view.SoDienThoai;
                khach.DiaChi = _view.DiaChi;

                _context.SaveChanges();
                _view.ShowMessage("Sửa thành công");
                LoadKhachThue();
            }
        }
        public void XoaKhach()
        {
            var khach = _context.KhachThues.Find(_view.SelectedKhachId);
            if (khach != null)
            {
                _context.KhachThues.Remove(khach);
                _context.SaveChanges();
                _view.ShowMessage("Xoa thanh cong");
                LoadKhachThue();
            }
        }
        public void TimKiem()
        {
            LoadKhachThue(_view.TimKiem);
        }
    }
}
