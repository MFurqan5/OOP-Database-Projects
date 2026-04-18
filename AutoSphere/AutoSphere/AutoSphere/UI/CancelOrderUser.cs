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
    public partial class CancelOrderUser : UserControl
    {
        string Name;
        public CancelOrderUser()
        {
            InitializeComponent();
            try
            {
                DataTable dt = CancelOrderD.View();
                DataGrid.DataSource = dt;
                DataGrid.Refresh();
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
                    int id = int.Parse(OrderID.Text);
                    CancelOrderB order = new CancelOrderB(id, Name);
                    string Message = CancelOrderD.Insert(order);
                    MessageBox.Show(Message, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow Row = DataGrid.Rows[e.RowIndex];
                    OrderID.Text = Row.Cells["order_id"].Value.ToString();
                    Name = Row.Cells["Name"].Value.ToString();
                }
            }
            catch
            {
                MessageBox.Show("Database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void OrderID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
