using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using AutoSphere.BL;

namespace AutoSphere.DL
{
    internal class PartRequestEmpD
    {
        public static DataTable View()
        {
            string Query = "SELECT part_id, part_name, quantity_available FROM inventory AS i;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
        public static string Insert(PartRequesEmpB part)
        {
            try
            {
                string Name = CustomerCredentials.Credentials[0].Name.ToString();
                int ID = GetID(Name);
                string Date = DateTime.Today.ToString("yyyy-MM-dd");
                int SID = GetStatus();
                string dateOnly = DateTime.Today.ToString("yyyy-MM-dd");
                string Query = $"INSERT INTO part_request (employee_id, part_id, quantity, status_id, date_requested) VALUES ({ID}, {part.ID}, {part.Quantity}, {SID}, '{dateOnly}');";
                SqlHelper.ExecuteDML(Query);
                return "Request Submitted";
            }
            catch (Exception ex)
            {
                return "Data already exist";
            }
        }
        public static int GetID(string Name)
        {
            string Query = $"SELECT user_id FROM users WHERE name = '{Name}';";
            DataTable dt = SqlHelper.GetDataTable(Query);
            int id = int.Parse(dt.Rows[0]["user_id"].ToString());
            return id;
        }
        public static int GetStatus()
        {
            string Query = $"SELECT lookup_id FROM lookup WHERE type = 'request_Status' and value = 'Pending';";
            DataTable dt = SqlHelper.GetDataTable(Query);
            int id = int.Parse(dt.Rows[0]["lookup_id"].ToString());
            return id;
        }
    }
}
