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
    public partial class OrderHistoryUser : UserControl
    {
        public OrderHistoryUser()
        {
            InitializeComponent();
            try
            {
                DataTable dt = OrderHistoryUserD.View();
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
    }
}
