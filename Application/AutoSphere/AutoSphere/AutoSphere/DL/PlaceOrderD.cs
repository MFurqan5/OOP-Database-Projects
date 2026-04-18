using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoSphere.BL;
using AutoSphere.UI;
using MySql.Data.MySqlClient;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AutoSphere.DL
{
    internal class PlaceOrderD
    {
        public static string Insert(PlaceOrderB order)
        {
            try
            {
                string Name = CustomerCredentials.Credentials[0].Name;
                string Username = CustomerCredentials.Credentials[0].Username;

                //MessageBox.Show(Username);

                int customerID = Customer(Name, Username);
                int VehicleID = Vehicle(order);
                int StatusID = Status(order);
                string dateOnly = DateTime.Today.ToString("yyyy-MM-dd");

                //string Query = $"CALL PlaceOrder({customerID}, {VehicleID}, '{order.Quantity}', {StatusID}, {dateOnly};)";

                // Correct way to create parameters for MySQL
                //                MySqlParameter[] parameters = {
                //    new MySqlParameter("@p_client_id", customerID),
                //    new MySqlParameter("@p_vehicle_id", VehicleID),
                //    new MySqlParameter("@p_order_quantity", order.Quantity),
                //    new MySqlParameter("@p_order_status_id", StatusID),
                //    new MySqlParameter("@p_order_date", DateTime.Parse(dateOnly))
                //};
                //                SqlHelper.ExecuteStoredProcedure(Query, parameters);
                //SqlHelper.ExecuteDML(Query);

                //DataTable result = SqlHelper.GetDataTable("PlaceOrder",
                //    new SqlParameter("@CustomerID", customerID),
                //    new SqlParameter("@VehicleID", VehicleID),
                //    new SqlParameter("@OrderQuantity", order.Quantity),
                //    new SqlParameter("@OrderStatusID", StatusID),
                //    new SqlParameter("@OrderDate", dateOnly)
                //).Tables[0];

                // Create MySQL parameters
                MySqlParameter[] parameters = {
    new MySqlParameter("@p_client_id", customerID),
    new MySqlParameter("@p_vehicle_id", VehicleID),
    new MySqlParameter("@p_order_quantity", order.Quantity),
    new MySqlParameter("@p_order_status_id", StatusID),
    new MySqlParameter("@p_order_date", DateTime.Parse(dateOnly))
};

                string resultMessage = SqlHelper.ExecuteStoredProcedureWithResult("PlaceOrder", parameters);
                //MessageBox.Show(resultMessage); // Show the message to user
                return resultMessage;
            }
            catch (Exception ex)
            {
                return "Database Error!!!";
            }
        }
        public static int Customer(string Name, string Username)
        {
            try
            {
                string Query = $"SELECT user_id FROM users WHERE (name = '{Name}' AND username = '{Username}');";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["user_id"].ToString());
                return id;
            }
            catch
            {
                return 0;
            }
        }
        public static int Vehicle(PlaceOrderB order)
        {
            try
            {
                string Query = $"SELECT vehicle_id FROM vehicle WHERE (name = '{order.Name}' AND model = '{order.Model}');";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["vehicle_id"].ToString());
                return id;
            }
            catch
            {
                return 0;
            }
        }
        public static int Status (PlaceOrderB order)
        {
            try
            {
                string Query = $"SELECT lookup_id FROM lookup WHERE (type = 'order_status' AND value = 'Pending');";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["lookup_id"].ToString());
                return id;
            }
            catch
            {
                return 0;
            }
        }
        public static DataTable View()
        {
            string Query = "SELECT* FROM view_vehicle_details;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
    }
}
