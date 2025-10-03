using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLChungCu.View
{
    public interface ILoginView
    {
        string Username { get; }
        string Password { get; }
        void Showmessage(string message);
        void closeForm();
        
            
     
    }
}
