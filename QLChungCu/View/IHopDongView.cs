using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static QLChungCu.Model.HopDong;

namespace QLChungCu.View
{
    public interface IHopDongView
    {
        int KhachID { get; }
        int PhongID { get; }
        DateTime NgayBatDau { get; }
        DateTime? NgayKetThuc { get; }
        string TimKiem { get; }
        void SetKhachList(List<LookupItem> items);
        void SetPhongList(List<LookupItem> items); // thường là phòng trống
        void SetHopDongList(List<HopDongViewModel> items);
        void ShowMessage(string message);
    }
}
