using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoSphere.UI
{
    public partial class AAllUsers : UserControl
    {
        public AAllUsers()
        {
            InitializeComponent();
            string Query = "SELECT * FROM users INNER JOIN roles ON roles.role_id = users.role_id WHERE name NOT LIKE '!%';";
            DataTable dt = SqlHelper.GetDataTable(Query);
            Allusers.DataSource = dt;
            Allusers.Refresh();
        }

        //private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
            
        //}
    }
}
