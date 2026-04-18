using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using AutoSphere.BL;
using AutoSphere.DL;
using Guna.UI2.WinForms;

namespace AutoSphere.UI
{
    public partial class VehiclesAdmin : UserControl
    {
        public VehiclesAdmin()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(Name.Text) || String.IsNullOrWhiteSpace(Model.Text) || !double.TryParse(Price.Text, out double amount) || Category.SelectedItem == null || !int.TryParse(Stock.Text, out int Quantity))
                {
                    MessageBox.Show("Please fill All fields carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                
                    string name = Name.Text;
                    string model = Model.Text;
                    double price = double.Parse(Price.Text);
                    string category = Category.SelectedItem.ToString();
                    int stock = int.Parse(Stock.Text);

                    VehicleB vehicle = new VehicleB(name, model, price, category, stock);
                    string Msg = VehicleD.Insert(vehicle);
                    MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DataGrid.Refresh();
                }
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(Name.Text) || String.IsNullOrWhiteSpace(Model.Text) || !double.TryParse(Price.Text, out double amount) || Category.SelectedItem == null || !int.TryParse(Stock.Text, out int Quantity))
                {
                    MessageBox.Show("Please fill All fields carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {

                    string name = Name.Text;
                    string model = Model.Text;
                    double price = double.Parse(Price.Text);
                    string category = Category.SelectedItem.ToString();
                    int stock = int.Parse(Stock.Text);

                    VehicleB vehicle = new VehicleB(name, model, price, category, stock);
                    string Msg = VehicleD.Update(vehicle);
                    MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DataGrid.Refresh();
                }
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(Name.Text) || String.IsNullOrWhiteSpace(Model.Text) || !double.TryParse(Price.Text, out double amount) || Category.SelectedItem == null || !int.TryParse(Stock.Text, out int Quantity))
            {
                MessageBox.Show("Please fill All fields carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    bool IsClear = true;
                    string name = Name.Text;
                    string model = Model.Text;
                    double price = double.Parse(Price.Text);
                    string category = Category.SelectedItem.ToString();
                    int stock = int.Parse(Stock.Text);

                    VehicleB vehicle = new VehicleB(name, model, price, category, stock);
                    string Msg = VehicleD.Delete(vehicle, ref IsClear);
                    if (IsClear)
                    {
                        MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DataGrid.Refresh();
                    }
                    else
                    {
                        MessageBox.Show(Msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch
                {
                    MessageBox.Show("Please Fill All fields Carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DataTable dt = VehicleD.View();
            DataGrid.DataSource = dt;

            DataGrid.AutoGenerateColumns = true;

            DataGrid.Refresh();
        }

        private void DataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Row = DataGrid.Rows[e.RowIndex];
                Name.Text = Row.Cells["name"].Value.ToString();
                Model.Text = Row.Cells["model"].Value.ToString();
                Price.Text = Row.Cells["price"].Value.ToString();
                Category.Text = Row.Cells["category_name"].Value.ToString();
                Stock.Text = Row.Cells["stock_qty"].Value.ToString();
            }
            //Name.ReadOnly = true;
            //Name.BackColor = SystemColors.Control;
            //Name.TabStop = false;
            //Name.Cursor = Cursors.IBeam; // Keep default, familiar behavior
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
