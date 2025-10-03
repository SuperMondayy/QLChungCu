using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLChungCu.View
{
    public interface IKhachThueView
    {
        string TimKiem { get; }
        string TenKhach { get; }
        string SoDienThoai { get; }
        string DiaChi { get; }
        void SetKhachThueList(object dataSource); // load dữ liệu ra DataGridView
        void ShowMessage(string message);

        int SelectedKhachId { get; }
    }
}
