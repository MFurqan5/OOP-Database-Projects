using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoSphere.DL;

namespace AutoSphere.UI
{
    public partial class ViewVehiclesUser : UserControl
    {
        public ViewVehiclesUser()
        {
            InitializeComponent();
            DataTable dt = ViewVehicleUserD.View();
            DataGrid.DataSource = dt;
            DataGrid.Refresh();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
