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
using QLChungCu.View;

namespace QLChungCu
{
    public partial class LoginForm : Form, ILoginView
    {
        private readonly LoginPresenter presenter;
        public LoginForm()
        {
            InitializeComponent();
            var optionsBuilder = new DbContextOptionsBuilder<QLPhongTroContext>();
            optionsBuilder.UseSqlServer("Server=ADMIN-PC;Database=QLPhongTroDB;Trusted_Connection=True;TrustServerCertificate=True;");
            var db = new QLPhongTroContext(optionsBuilder.Options);
            presenter = new LoginPresenter(this, db);
        }

        public string Username => txtUser.Text;

        public string Password => txtPassWord.Text;

        public void closeForm() => this.DialogResult = DialogResult.OK;

        public void Showmessage(string message) => MessageBox.Show(message);


        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }
        

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            presenter.login();
        }
    }
}
