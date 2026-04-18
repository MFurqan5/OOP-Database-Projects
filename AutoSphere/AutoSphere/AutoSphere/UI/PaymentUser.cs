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

namespace AutoSphere.UI
{
    public partial class PaymentUser : UserControl
    {
        public static int OID;
        public PaymentUser()
        {
            InitializeComponent();
            try
            {
                DataTable dt = PaymentUserD.View();
                DataGrid.DataSource = dt;
                DataGrid.Refresh();
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(OrderID.Text, out int Id))
                {
                    MessageBox.Show("Please Fill Order ID Field Carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    //int id = int.Parse(OrderID.Text);
                    //CancelOrderB order = new CancelOrderB(id, Name);
                    //string Message = CancelOrderD.Insert(order);
                    //MessageBox.Show(Message, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //private void DataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    try
        //    {
        //        if (e.RowIndex >= 0)
        //        {
        //            DataGridViewRow Row = DataGrid.Rows[e.RowIndex];
        //            OrderID.Text = Row.Cells["order_id"].Value.ToString();
        //            OID = int.Parse(Row.Cells["order_id"].Value.ToString());
        //            Name = Row.Cells["Name"].Value.ToString();
        //        }
        //    }
        //    catch
        //    {
        //        MessageBox.Show("Database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        //    }
        //}

        private void guna2Button4_Click_1(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            //    // Create a new instance of the UserControl
            PaymentTwoUser users = new PaymentTwoUser();

            //    // Set the UserControl to fill the panel
            users.Dock = DockStyle.Fill;

            //    // Add the new UserControl to the panel
            panel1.Controls.Add(users);
        }

        private void DataGrid_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow Row = DataGrid.Rows[e.RowIndex];
                    OrderID.Text = Row.Cells["order_id"].Value.ToString();
                    OID = int.Parse(Row.Cells["order_id"].Value.ToString());
                    //Name = Row.Cells["Name"].Value.ToString();
                    //MessageBox.Show("REach", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            catch
            {
                MessageBox.Show("Database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void DataGrid_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
