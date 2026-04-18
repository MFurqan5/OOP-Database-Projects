using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.DL
{
    internal class PartRequestAdminD
    {
        public static DataTable View()
        {
            string Query = "SELECT u.name, i.part_name, quantity, date_requested FROM part_request AS p INNER JOIN users AS u ON p.employee_id = u.user_id\r\nINNER JOIN inventory AS i ON i.part_id = p.part_id;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
    }
}
