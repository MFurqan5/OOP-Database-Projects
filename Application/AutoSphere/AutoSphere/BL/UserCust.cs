using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoSphere.BL
{
    internal class UserCust : LOgin, IDashboard
    {
        public UserCust()
        {
        }
        public UserCust(string Username, string Password, string RoleName) : base(Username, Password, RoleName)
        {
        }
        public UserCust(string Name, string Username, string Password, string RoleName) : base(Name, Username, Password, RoleName)
        {
        }
        public void ShowMessage()
        {
            MessageBox.Show("Welcome Customer", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
