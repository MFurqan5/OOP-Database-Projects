using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSphere.BL;

namespace AutoSphere.DL
{
    internal class VehicleD
    {
        public static string Insert(VehicleB vehicle)
        {
            try
            {
                int id = ID(vehicle);
                string Query = $"INSERT INTO vehicle (name, model, price, category_id, stock_qty) VALUES ('{vehicle.Name}', '{vehicle.Model}', {vehicle.Price}, {id}, '{vehicle.Stock}');";
                SqlHelper.ExecuteDML(Query);
                return "Vehicle Added";
            }
            catch (Exception ex)
            {
                return "Data already exist";
            }
        }
        public static string Update(VehicleB vehicle)
        {
            try
            {
                bool ISExist = true;
                bool IsNameExist = Model(vehicle);
                int id = ID(vehicle);
                if (ISExist && IsNameExist)
                {
                    string Query = $"UPDATE vehicle SET name='{vehicle.Name}', model='{vehicle.Model}', price={vehicle.Price}, category_id={id}, stock_qty={vehicle.Stock}";
                    SqlHelper.ExecuteDML(Query);
                    return "Vehicle's Data Updated";
                }
                else
                {
                    return "Duplicate Entry Not Allowed";
                }
            }
            catch (Exception ex)
            {
                return "Data already exist";
            }
        }
        public static string Delete(VehicleB vehicle, ref bool IsClear)
        {
            try
            {
                bool IsFound = true;
                if (IsFound)
                {
                    int id = VehicleID(vehicle, ref IsFound);
                    string Query = $"DELETE FROM vehicle WHERE vehicle_id={id};";
                    SqlHelper.ExecuteDML(Query);
                    return "Vehicle's Data Deleted";
                }
                else
                {
                    IsClear = false;
                    return "Vehicle Not Found";
                }
            }
            catch (Exception ex)
            {
                return "Data already exist";
            }
        }
        public static DataTable View()
        {
            string Query = "SELECT name, model, price, category_name, stock_qty FROM vehicle AS v INNER JOIN vehicle_category AS vc ON v.category_id = vc.category_id;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
        public static int ID(VehicleB vehicle)
        {
            try
            {
                string Query = $"SELECT category_id FROM vehicle_category WHERE category_name = '{vehicle.Category}';";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["category_id"].ToString());
                return id;
            }
            catch
            {
                return 0;
            }
        }
        public static int VehicleID(VehicleB vehicle, ref bool IsFound)
        {
            try
            {
                string Query = $"SELECT vehicle_id FROM vehicle WHERE name = '{vehicle.Name}';";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["vehicle_id"].ToString());
                return id;
            }
            catch
            {
                IsFound = false;
                return 0;
            }
        }
        public static bool Model(VehicleB vehicle)
        {
            try
            {
                string Query = $"SELECT name, model FROM vehicle;";
                DataTable dt = SqlHelper.GetDataTable(Query);
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["name"] == vehicle.Name && dr["model"] == vehicle.Model)
                    {
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
