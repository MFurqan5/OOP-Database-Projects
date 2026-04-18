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
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            FeedbackUser feedback = new FeedbackUser();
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

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            ViewVehiclesUser view = new ViewVehiclesUser();
            view.Dock = DockStyle.Fill;
            Content.Controls.Add(view);
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            PlaceOrderUser order = new PlaceOrderUser();
            order.Dock = DockStyle.Fill;
            Content.Controls.Add(order);
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            CancelOrderUser order = new CancelOrderUser();
            order.Dock = DockStyle.Fill;
            Content.Controls.Add(order);
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            OrderHistoryUser order = new OrderHistoryUser();
            order.Dock = DockStyle.Fill;
            Content.Controls.Add(order);
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            PaymentUser payment = new PaymentUser();
            payment.Dock = DockStyle.Fill;
            Content.Controls.Add(payment);
        }

        private void paymentUser2_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Content.Controls.Clear();
            ProfileCust profile = new ProfileCust();
            profile.Dock = DockStyle.Fill;
            Content.Controls.Add(profile);
        }
    }
}
