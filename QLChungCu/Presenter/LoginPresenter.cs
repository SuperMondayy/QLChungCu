using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLChungCu.Model;
using QLChungCu.View;

namespace QLChungCu.Presenter
{
    internal class LoginPresenter
    {
        private readonly ILoginView _loginView;
        private readonly QLPhongTroContext _QLPhongTroContext;
        
        

        public LoginPresenter(ILoginView loginView, QLPhongTroContext qLPhongTroContext)
        {
            _loginView = loginView;
            _QLPhongTroContext = qLPhongTroContext;
        }

        

        public void login()
        {
            var user = _QLPhongTroContext.Users.FirstOrDefault(u=>u.Username == _loginView.Username);
            if (user != null && VerifyPassword(_loginView.Password, user.PasswordHash))
            {
                _loginView.Showmessage("Đăng nhập thành công");
                _loginView.closeForm();
                

            }
            else
            {
                _loginView.Showmessage("Sai tài khoản hoặc mật khẩu");
            }
        }
            private bool VerifyPassword(string password, string passwordHash)
        {
            // TODO: dùng hash + salt, demo thì để plaintext
            return password == passwordHash;
        }
    }
    
}
