using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoSphere.UI
{
    public partial class AUsermanagementHome : UserControl
    {
        public AUsermanagementHome()
        {
            InitializeComponent();
        }

        //private void guna2Button1_Click(object sender, EventArgs e)
        //{
        //    panel1.Controls.Clear();

        //    // Create a new instance of the UserControl
        //    AAllUsers users = new AAllUsers();

        //    // Set the UserControl to fill the panel
        //    users.Dock = DockStyle.Fill;

        //    // Add the new UserControl to the panel
        //    panel1.Controls.Add(users);
        //}

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {

        }

        private void AUsermanagementHome_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            //    // Create a new instance of the UserControl
            AAllUsers users = new AAllUsers();

            //    // Set the UserControl to fill the panel
            users.Dock = DockStyle.Fill;

            //    // Add the new UserControl to the panel
            panel1.Controls.Add(users);
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            //    // Create a new instance of the UserControl
            AUserManageU users = new AUserManageU();

            //    // Set the UserControl to fill the panel
            users.Dock = DockStyle.Fill;

            //    // Add the new UserControl to the panel
            panel1.Controls.Add(users);
        }
    }
}
