using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLChungCu.Model;
using QLChungCu.Presenter;

namespace QLChungCu.View
{
    public partial class HopDongForm : Form, IHopDongView
    {
        private readonly HopDongPresenter _presenter;
        public HopDongForm()
        {
            InitializeComponent();
            _presenter = new HopDongPresenter(this, new QLPhongTroContext());

            Load += HopDongForm_Load;
            dgvHopDong.CellClick += DgvHopDong_CellClick;

            btnTaoHD.Click += (s, e) => _presenter.TaoHopDong();
            btnSuaHD.Click += (s, e) =>
            {
                if (dgvHopDong.CurrentRow != null)
                {
                    int id = (int)dgvHopDong.CurrentRow.Cells["HopDongId"].Value;
                    _presenter.SuaHopDong(id);
                }
            };
            btnXoaHD.Click += (s, e) =>
            {
                if (dgvHopDong.CurrentRow != null)
                {
                    int id = (int)dgvHopDong.CurrentRow.Cells["HopDongId"].Value;
                    _presenter.XoaHopDong(id);
                }
            };
            btnKetThucHD.Click += (s, e) =>
            {
                if (dgvHopDong.CurrentRow != null)
                {
                    int id = (int)dgvHopDong.CurrentRow.Cells["HopDongId"].Value;
                    _presenter.KetThucHopDong(id);
                }
            };
            btnTimKiem.Click += (s, e) => _presenter.TimKiemHopDong();
        }
        private void HopDongForm_Load(object sender, EventArgs e)
        {
            cbTrangThai.Checked = true;
            cbTrangThai.Enabled = false; // Không cho người dùng thao tác trực tiếp
            _presenter.LoadAll();
        }

        public int KhachID => cbKhachThue.SelectedValue != null ? (int)cbKhachThue.SelectedValue : 0;

        public int PhongID => cbPhong.SelectedValue != null ? (int)cbPhong.SelectedValue : 0;

        public DateTime NgayBatDau => dtpNgayBD.Value;

        public DateTime? NgayKetThuc => cbTrangThai.Checked ? dtpNgayKT.Value : (DateTime?)null;

        public string TimKiem => txtTimKiem.Text;

        public void SetHopDongList(List<HopDong.HopDongViewModel> items)
        {
            dgvHopDong.DataSource = null;
            dgvHopDong.DataSource = items;
        }

        public void SetKhachList(List<HopDong.LookupItem> items)
        {
            cbKhachThue.DataSource = items;
            cbKhachThue.DisplayMember = "Name";
            cbKhachThue.ValueMember = "Id";
        }

        public void SetPhongList(List<HopDong.LookupItem> items)
        {
            cbPhong.DataSource = items;
            cbPhong.DisplayMember = "Name";
            cbPhong.ValueMember = "Id";
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }
        private void DgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvHopDong.Rows[e.RowIndex];

                cbKhachThue.Text = row.Cells["TenKhach"].Value?.ToString();
                cbPhong.Text = row.Cells["MaPhong"].Value?.ToString();

                dtpNgayBD.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);

                if (row.Cells["NgayKetThuc"].Value != null && row.Cells["NgayKetThuc"].Value.ToString() != "")
                {
                    dtpNgayKT.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
                }

                // true = Đang thuê, false = Đã kết thúc
                cbTrangThai.Checked = Convert.ToBoolean(row.Cells["TrangThai"].Value);
            }
        }

        private void btnTaoHD_Click(object sender, EventArgs e)
        {

        }

        private void btnSuaHD_Click(object sender, EventArgs e)
        {

        }

        private void btnXoaHD_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.CurrentRow != null)
            {
                int id = (int)dgvHopDong.CurrentRow.Cells["HopDongID"].Value;
                _presenter.XoaHopDong(id);
            }
        }
    }
}
