using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoSphere.BL
{
    internal class UserAdmin : LOgin, IDashboard
    {
        public UserAdmin()
        {
        }
        public UserAdmin(string Username, string Password, string RoleName) : base(Username, Password, RoleName)
        {
        }
        public UserAdmin(string Name, string Username, string Password, string RoleName) : base(Name, Username, Password, RoleName)
        {
        }
        public void ShowMessage()
        {
            MessageBox.Show("Welcome Admin", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
