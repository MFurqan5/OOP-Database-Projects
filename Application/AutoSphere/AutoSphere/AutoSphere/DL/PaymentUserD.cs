using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.DL
{
    internal class PaymentUserD
    {
        public static DataTable View()
        {
            string Query = "SELECT * FROM vw_order_details;"; 
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
    }
}
