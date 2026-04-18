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

namespace AutoSphere.UI
{
    public partial class FeedbackAdminEmploy : UserControl
    {
        public FeedbackAdminEmploy()
        {
            InitializeComponent();
            string Query = "SELECT name, comment, value AS Rating, date FROM users AS u INNER JOIN feedback As f ON f.client_id=u.user_id INNER JOIN lookup AS l ON l.lookup_id=f.rating_id;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            DataGrid.DataSource = dt;
            DataGrid.Refresh();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
