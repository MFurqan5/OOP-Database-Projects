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
    public partial class InventoryAdmin : UserControl
    {
        public InventoryAdmin()
        {
            InitializeComponent();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(Name.Text) || !int.TryParse(Quantity.Text, out int Qun) || String.IsNullOrWhiteSpace(Supplier.Text) || !double.TryParse(Price.Text, out double Cost))
            {
                MessageBox.Show("Please fill All fields carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    bool IsClear = true;
                    string name = Name.Text;
                    int quantity = int.Parse(Quantity.Text);
                    string supplier = Supplier.Text;
                    double ItemPrice = double.Parse(Price.Text);

                    InventoryB inventory = new InventoryB(name, quantity, supplier, ItemPrice);
                    string Msg = InventoryD.Update(inventory, ref IsClear);
                    if (IsClear)
                    {
                        MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(Msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch
                {
                    MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(Name.Text) || !int.TryParse(Quantity.Text, out int Qun) || String.IsNullOrWhiteSpace(Supplier.Text) || !double.TryParse(Price.Text, out double Cost))
            {
                MessageBox.Show("Please fill All fields carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    bool IsClear = true;
                    string name = Name.Text;
                    int quantity = int.Parse(Quantity.Text);
                    string supplier = Supplier.Text;
                    double ItemPrice = double.Parse(Price.Text);

                    InventoryB inventory = new InventoryB(name, quantity, supplier, ItemPrice);
                    string Msg = InventoryD.Delete(inventory, ref IsClear);
                    if (IsClear)
                    {
                        MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(Msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch
                {
                    MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(Name.Text) || !int.TryParse(Quantity.Text, out int Qun) || String.IsNullOrWhiteSpace(Supplier.Text) || !double.TryParse(Price.Text, out double Cost))
            {
                MessageBox.Show("Please fill All fields carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    string name = Name.Text;
                    int quantity = int.Parse(Quantity.Text);
                    string supplier = Supplier.Text;
                    double ItemPrice = double.Parse(Price.Text);

                    InventoryB inventory = new InventoryB(name, quantity, supplier, ItemPrice);
                    string Msg = InventoryD.Insert(inventory);
                    MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DataTable dt = InventoryD.View();
            DataGrid.DataSource = dt;
            DataGrid.Refresh();
        }

        private void DataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Row = DataGrid.Rows[e.RowIndex];
                Name.Text = Row.Cells["part_name"].Value.ToString();
                Quantity.Text = Row.Cells["quantity_available"].Value.ToString();
                Supplier.Text = Row.Cells["supplier_name"].Value.ToString();
                Price.Text = Row.Cells["cost"].Value.ToString();

            }
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DataGrid_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
