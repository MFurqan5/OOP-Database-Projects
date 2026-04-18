using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using AutoSphere.Report;

namespace AutoSphere.UI
{
    public partial class ReportsAdminHome : UserControl
    {
        public ReportsAdminHome()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            OrderReport report1 = new OrderReport();
            report1.Show();
            report1.Location = this.Location;
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            OrderReport report1 = new OrderReport();
            report1.Show();
            report1.Location = this.Location;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            InventoryReport report2 = new InventoryReport();
            report2.Show();
            report2.Location = this.Location;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            FeedbackReport report2 = new FeedbackReport();
            report2.Show();
            report2.Location = this.Location;
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            PaymentFormReport report2 = new PaymentFormReport();
            report2.Show();
            report2.Location = this.Location;
        }
    }
}
