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
    public partial class PartRequestEmp : UserControl
    {
        public PartRequestEmp()
        {
            InitializeComponent();
            try
            {
                DataTable dt = PartRequestEmpD.View();
                DataGrid.DataSource = dt;
                DataGrid.Refresh();
            }
            catch
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Row = DataGrid.Rows[e.RowIndex];
                ID.Text = Row.Cells["part_id"].Value.ToString();
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(ID.Text, out int Qun) || !int.TryParse(Quantity.Text, out int Cost))
            {
                MessageBox.Show("Please fill All fields carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    int id = int.Parse(ID.Text);
                    int quantity = int.Parse(Quantity.Text);

                    PartRequesEmpB part = new PartRequesEmpB(id, quantity);
                    string Msg = PartRequestEmpD.Insert(part);
                    MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
