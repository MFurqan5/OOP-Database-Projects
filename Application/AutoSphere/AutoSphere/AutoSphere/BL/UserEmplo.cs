using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoSphere.BL
{
    internal class UserEmplo : LOgin, IDashboard
    {
        public UserEmplo()
        {
        }
        public UserEmplo(string Username, string Password, string RoleName) : base(Username, Password, RoleName)
        {
        }
        public UserEmplo(string Name, string Username, string Password, string RoleName) : base(Name, Username, Password, RoleName)
        {
        }
        public void ShowMessage()
        {
            MessageBox.Show("Welcome Employee", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
