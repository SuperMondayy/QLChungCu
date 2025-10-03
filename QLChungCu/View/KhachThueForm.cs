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
    public partial class KhachThueForm : Form, IKhachThueView
    {
        private readonly KhachThuePresenter _presenter;
        public KhachThueForm()
        {
            InitializeComponent();
            _presenter = new KhachThuePresenter(this, new QLPhongTroContext());
            _presenter.LoadKhachThue();
        }

        public string TenKhach => txtTenKhach.Text.Trim();

        public string SoDienThoai => txtSDT.Text.Trim();

        public string DiaChi => txtDiaChi.Text.Trim();
        public string TimKiem => txtTimKiem.Text.Trim();

        public int SelectedKhachId
        {
            get
            {
                if (dgvKhachThue.CurrentRow != null)
                    return (int)dgvKhachThue.CurrentRow.Cells["MaKhach"].Value;
                return 0;
            }
        }





        public void SetKhachThueList(object dataSource)
        {
            dgvKhachThue.DataSource = dataSource;
            if (dgvKhachThue.Columns["MaKhach"] != null)
                dgvKhachThue.Columns["MaKhach"].Visible = false;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void dgvKhachThue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvKhachThue.CurrentRow != null)
            {
                txtTenKhach.Text = dgvKhachThue.CurrentRow.Cells["TenKhach"].Value?.ToString();
                txtSDT.Text = dgvKhachThue.CurrentRow.Cells["SoDienThoai"].Value?.ToString();
                txtDiaChi.Text = dgvKhachThue.CurrentRow.Cells["DiaChi"].Value?.ToString();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            _presenter.TimKiem();
        }

        private void btnThemKhach_Click(object sender, EventArgs e)
        {
            _presenter.ThemKhach();
        }

        private void btnSuaKhach_Click(object sender, EventArgs e)
        {
            _presenter.SuaKhach();
        }

        private void btnXoaKhach_Click(object sender, EventArgs e)
        {
            _presenter.XoaKhach();
        }

        private void KhachThueForm_Load(object sender, EventArgs e)
        {
            _presenter.LoadKhachThue();
        }
    }
}
