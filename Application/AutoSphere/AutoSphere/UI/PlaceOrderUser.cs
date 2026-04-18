using System;
using System.Collections;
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
    public partial class PlaceOrderUser : UserControl
    {
        public PlaceOrderUser()
        {
            InitializeComponent();
            try
            {
                DataTable dt = PlaceOrderD.View();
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
                if (String.IsNullOrWhiteSpace(Name.Text) || String.IsNullOrWhiteSpace(Model.Text) || !int.TryParse(Quantity.Text, out int amount))
                {
                    MessageBox.Show("Please fill All fields carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {

                    string name = Name.Text;
                    string model = Model.Text;
                    int quantity = int.Parse(Quantity.Text);

                    PlaceOrderB order = new PlaceOrderB(name, model, quantity);
                    string Msg = PlaceOrderD.Insert(order);
                    MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DataGrid.Refresh();
                }
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow Row = DataGrid.Rows[e.RowIndex];
                    Name.Text = Row.Cells["name"].Value.ToString();
                    Model.Text = Row.Cells["model"].Value.ToString();
                    Quantity.Text = Row.Cells["stock_qty"].Value.ToString();

                }
            }
            catch
            {
                MessageBox.Show("Database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
