using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSphere.BL;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;

namespace AutoSphere.DL
{
    internal class CancelOrderD
    {
        public static string Insert(CancelOrderB order)
        {
            try
            {

                //MessageBox.Show(Username);

                int customerID = Customer(order);
                int StatusID = Status(order);
                //string CancelDate = DateTime.Today.ToString("yyyy-MM-dd");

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
    new MySqlParameter("@p_order_id", order.OrderID),
    new MySqlParameter("@p_cancel_date", DateTime.Now.Date), // or any specific cancel date
    new MySqlParameter("@p_status_id", StatusID),      // e.g., 3 = Cancelled
    new MySqlParameter("@p_user_id", customerID)
};

                string resultMessage = SqlHelper.ExecuteStoredProcedureWithResult("CancelOrder", parameters);
                // Optionally show result to user
                // MessageBox.Show(resultMessage);
                return resultMessage;

            }
            catch (Exception ex)
            {
                return $"Database Error: {ex.Message}";
            }
        }
        public static DataTable View()
        {
            string Query = "SELECT order_id, u.name AS Name, v.name, v.model, order_date, l.value AS Status, quantity FROM `order` AS o INNER JOIN users AS u ON u.user_id = o.client_id INNER JOIN vehicle AS v ON v.vehicle_id = o.vehicle_id INNER JOIN lookup AS l ON l.lookup_id = o.status_id;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
        public static int Customer(CancelOrderB order)
        {
            try
            {
                string Query = $"SELECT user_id FROM users INNER JOIN `order` AS o ON users.user_id = o.client_id WHERE (name = '{order.Name}' AND order_id = {order.OrderID});";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["user_id"].ToString());
                return id;
            }
            catch
            {
                return 0;
            }
        }
        public static int Status(CancelOrderB order)
        {
            try
            {
                string Query = $"SELECT lookup_id FROM lookup WHERE (type = 'order_status' AND value = 'Cancel');";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["lookup_id"].ToString());
                return id;
            }
            catch
            {
                return 0;
            }
        }
    }
}
