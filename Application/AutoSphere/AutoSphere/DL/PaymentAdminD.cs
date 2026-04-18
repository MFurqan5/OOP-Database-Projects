using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.DL
{
    internal class PaymentAdminD
    {
        public static DataTable View()
        {
            string Query = "SELECT * FROM vw_unpaid_payments;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
    }
}
