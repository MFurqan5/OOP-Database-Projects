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
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

        private void Content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            FeedbackAdminEmploy feedback = new FeedbackAdminEmploy();
            feedback.Dock = DockStyle.Fill;
            Content.Controls.Add(feedback);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            this.Hide();
            login.Show();
            login.Location = this.Location;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            PaymentReceive payment = new PaymentReceive();
            payment.Dock = DockStyle.Fill;
            Content.Controls.Add(payment);
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            InventoryAdmin inven = new InventoryAdmin();
            inven.Dock = DockStyle.Fill;
            Content.Controls.Add(inven);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            OrderEmp order = new OrderEmp();
            order.Dock = DockStyle.Fill;
            Content.Controls.Add(order);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            ProfileCust profile = new ProfileCust();
            profile.Dock = DockStyle.Fill;
            Content.Controls.Add(profile);
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            PartRequestEmp part = new PartRequestEmp();
            part.Dock = DockStyle.Fill;
            Content.Controls.Add(part);
        }
    }
}
