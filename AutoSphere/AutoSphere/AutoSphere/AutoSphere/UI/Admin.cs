using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Protobuf.Reflection;

namespace AutoSphere.UI
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            this.Hide();
            login.Show();
            login.Location = this.Location;
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            FeedbackAdminEmploy feedback = new FeedbackAdminEmploy();
            feedback.Dock = DockStyle.Fill;
            Content.Controls.Add(feedback);
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            VehiclesAdmin vehicle = new VehiclesAdmin();
            vehicle.Dock = DockStyle.Fill;
            Content.Controls.Add(vehicle);
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            Supplier supplier = new Supplier();
            supplier.Dock = DockStyle.Fill;
            Content.Controls.Add(supplier);
        }

        private void Content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            InventoryAdmin inventory = new InventoryAdmin();
            inventory.Dock = DockStyle.Fill;
            Content.Controls.Add(inventory);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            AUsermanagementHome editions = new AUsermanagementHome();
            editions.Dock = DockStyle.Fill;
            Content.Controls.Add(editions);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
