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
    public partial class Supplier : UserControl
    {
        public Supplier()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string name = Name.Text;
            string phone = Phone.Text;
            string address = Address.Text;

            SupplierB supplier = new SupplierB(name, phone, address);
            string Msg = SupplierD.Insert(supplier);
            MessageBox.Show(Msg,"OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string name = Name.Text;
            string phone = Phone.Text;
            string address = Address.Text;

            SupplierB supplier = new SupplierB(name, phone, address);
            string Msg = SupplierD.Insert(supplier);
            MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            string name = Name.Text;
            string phone = Phone.Text;
            string address = Address.Text;

            SupplierB supplier = new SupplierB(name, phone, address);
            string Msg = SupplierD.Delete(supplier);
            MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            DataTable dt = SupplierD.View();
            DataGrid.DataSource = dt;
            DataGrid.Refresh();
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Row = DataGrid.Rows[e.RowIndex];
                Name.Text = Row.Cells["name"].Value.ToString();
                Phone.Text = Row.Cells["contact_number"].Value.ToString();
                Address.Text = Row.Cells["address"].Value.ToString();
            }
        }
    }
}
