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
using AutoSphere.DL;
using Mysqlx.Crud;

namespace AutoSphere.UI
{
    public partial class PaymentTwoUser : UserControl
    {
        int OID;
        public PaymentTwoUser()
        {
            InitializeComponent();
            Orderid.Text = PaymentUser.OID.ToString();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (!int.TryParse(Amount.Text, out int Id) || String.IsNullOrWhiteSpace(from.Text) || String.IsNullOrWhiteSpace(To.Text))
            //    {
            //        MessageBox.Show("Please Fill All Fields Carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //    }
            //    else
            //    {
            //        string From = from.Text;
            //        string to = To.Text;
            //        double amount = double.Parse(Amount.Text);
            //        PaymentTwoUserB payment = new PaymentTwoUserB(From, to, amount);
            //        string Msg = PaymentTwoUserD.Insert(payment);
            //        MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
            //catch
            //{
            //    MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(Amount.Text, out int Id) || String.IsNullOrWhiteSpace(from.Text) || String.IsNullOrWhiteSpace(To.Text))
                {
                    MessageBox.Show("Please Fill All Fields Carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    string From = from.Text;
                    string to = To.Text;
                    double amount = double.Parse(Amount.Text);
                    PaymentTwoUserB payment = new PaymentTwoUserB(From, to, amount);
                    string Msg = PaymentTwoUserD.Insert(payment);
                    MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
