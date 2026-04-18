using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoSphere.BL;

namespace AutoSphere.UI
{
    public partial class ProfileCust : UserControl
    {
        public ProfileCust()
        {
            InitializeComponent();
            Name.Text = CustomerCredentials.Credentials[0].Name;
            Email.Text = CustomerCredentials.Credentials[0].Email;
            Username.Text = CustomerCredentials.Credentials[0].Username;
            Password.Text = CustomerCredentials.Credentials[0].Password;
            Phone.Text = CustomerCredentials.Credentials[0].Phone;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
