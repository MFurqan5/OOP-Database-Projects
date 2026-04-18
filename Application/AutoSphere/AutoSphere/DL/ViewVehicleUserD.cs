using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.DL
{
    internal class ViewVehicleUserD
    {
        public static DataTable View()
        {
            string Query = "SELECT name, model, price, category_name, stock_qty FROM vehicle AS v INNER JOIN vehicle_category AS vc ON v.category_id = vc.category_id;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }

    }
}
