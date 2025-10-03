using QLChungCu.View;

namespace QLChungCu
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void btnQLKhachThue_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn MainForm
            KhachThueForm khachThue = new KhachThueForm();
            khachThue.ShowDialog();
            this.Show();
        }
        private void btnQLPhong_Click(object sender, EventArgs e)
        {
            this.Hide();
            PhongForm phongForm = new PhongForm();
            phongForm.ShowDialog();
            this.Show();
        }

        

        private void btnThongke_Click(object sender, EventArgs e)
        {

        }

        private void btnQLHopDong_Click(object sender, EventArgs e)
        {
            this.Hide();
            HopDongForm hopDongForm = new HopDongForm();
            hopDongForm.ShowDialog();
            this.Show();
        }
        
    }
}
