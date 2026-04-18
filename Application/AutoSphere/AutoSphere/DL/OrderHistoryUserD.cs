using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoSphere.BL;

namespace AutoSphere.DL
{
    internal class OrderHistoryUserD
    {
        public static DataTable View()
        {
            try
            {
                string name = CustomerCredentials.Credentials[0].Name;//error
                string query = $"SELECT * FROM view_order_details WHERE Name = '{name}'"; 
                DataTable dt = SqlHelper.GetDataTable(query);

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
                return null;
            }

        }
    }
}
