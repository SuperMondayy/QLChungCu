using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QLChungCu.Model;
using QLChungCu.Presenter;

namespace QLChungCu.View
{
    public partial class PhongForm : Form, IPhongView
    {
        private readonly PhongPresenter _presenter;
        public PhongForm()
        {
            InitializeComponent();
            _presenter = new PhongPresenter(this, new QLPhongTroContext());


            cbTinhTrang.SelectedIndex = 0;

            _presenter.LoadPhong();
        }


        #region IPhongView Implementation
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TimKiem => txtTimKiem.Text;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MaPhong
        {
            get => txtMaPhong.Text;
            set => txtMaPhong.Text = value;
        }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LoaiPhong
        {
            get => txtLoaiPhong.Text;
            set => txtLoaiPhong.Text = value;
        }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TinhTrang
        {
            get => cbTinhTrang.Text;
            set => cbTinhTrang.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Gia
        {
            get => txtGia.Text;
            set => txtGia.Text = value;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void SetPhongList(List<Phong> phongList)
        {
            dgvPhong.DataSource = null;
            dgvPhong.DataSource = phongList;
        }
        #endregion

        private void label2_Click(object sender, EventArgs e)
        {

        }



        private void txtLoaiPhong_TextChanged(object sender, EventArgs e)
        {

        }
        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvPhong.Rows[e.RowIndex];

                txtMaPhong.Text = row.Cells["MaPhong"].Value?.ToString();
                txtLoaiPhong.Text = row.Cells["LoaiPhong"].Value?.ToString();
                cbTinhTrang.Text = (bool)row.Cells["TinhTrang"].Value ? "Đã thuê" : "Trống";
                txtGia.Text = row.Cells["Gia"].Value?.ToString();
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaPhong_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGia_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            _presenter.TimKiemPhong();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _presenter.ThemPhong();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvPhong.CurrentRow != null)
            {
                int id = (int)dgvPhong.CurrentRow.Cells["ID"].Value;
                _presenter.SuaPhong(id);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhong.CurrentRow != null)
            {
                var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa phòng này?", "Xác nhận",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    int id = (int)dgvPhong.CurrentRow.Cells["ID"].Value;
                    _presenter.XoaPhong(id);
                }
            }
        }

        private void PhongForm_Load(object sender, EventArgs e)
        {
            _presenter.LoadPhong();
        }
    }
}
