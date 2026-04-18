using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSphere.BL;

namespace AutoSphere.DL
{
    internal class InventoryD
    {
        public static string Insert(InventoryB inventory)
        {
            try
            {
                bool IsFound = true;
                int id = ID(inventory, ref IsFound);
                if (IsFound)
                {
                    string dateOnly = DateTime.Today.ToString("yyyy-MM-dd");
                    string Query = $"INSERT INTO inventory (part_name, quantity_available, supplier_id, cost, date) VALUES ('{inventory.Name}', '{inventory.Quantity}', {id}, {inventory.Cost}, '{dateOnly}');";
                    SqlHelper.ExecuteDML(Query);
                    return "Inventory Updated";
                }
                else
                {
                    return "Supplier not Found";
                }
            }
            catch (Exception ex)
            {
                return "Data already exist";
            }
        }
        public static string Update(InventoryB inventory, ref bool IsClear)
        {
            try
            {
                bool IsFound = true;
                bool ISPartFound = true;
                int Pid = PartID(inventory, ref ISPartFound);
                int id = ID(inventory, ref IsFound);

                if (IsFound)
                {
                    if (ISPartFound)
                    {
                        string dateOnly = DateTime.Today.ToString("yyyy-MM-dd");
                        string Query = $"UPDATE inventory SET part_name='{inventory.Name}', quantity_available='{inventory.Quantity}', supplier_id='{id}', cost={inventory.Cost}, date='{dateOnly}' WHERE part_id={Pid};";
                        SqlHelper.ExecuteDML(Query);
                        return "Inventory Updated";
                    }
                    else
                    {
                        IsClear = false;
                        return "Part not Found";
                    }
                }
                else
                {
                    IsClear= false;
                    return "Supplier not Found";
                }
            }
            catch (Exception ex)
            {
                return "Data already exist";
            }
        }
        public static string Delete(InventoryB inventory, ref bool IsClear)
        {
            try
            {
                bool ISPartFound = true;
                int Pid = PartID(inventory, ref ISPartFound);
                

                if (ISPartFound)
                {
                    string Query = $"DELETE FROM inventory WHERE part_id={Pid};";
                    SqlHelper.ExecuteDML(Query);
                    return "Inventory's Item Deleted";
                }
                else
                {
                    IsClear = false;
                    return "Part not Found";
                }
            }
            catch (Exception ex)
            {
                return "Data already exist";
            }
        }
        public static DataTable View()
        {
            string Query = "SELECT part_name, quantity_available, name AS supplier_name, cost, date FROM inventory AS i INNER JOIN supplier AS s ON s.supplier_id = i.supplier_id;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
        public static int ID(InventoryB inventory, ref bool IsFound)
        {
            try
            {
                string Query = $"SELECT supplier_id FROM supplier WHERE name = '{inventory.Supplier}';";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["supplier_id"].ToString());
                return id;
            }
            catch
            {
                IsFound = false;
                return 0;
            }
        }
        public static int PartID(InventoryB inventory, ref bool IsPartFound)
        {
            try
            {
                string Query = $"SELECT part_id FROM inventory WHERE part_name = '{inventory.Name}';";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["part_id"].ToString());
                return id;
            }
            catch
            {
                IsPartFound = false;
                return 0;
            }
        }
    }
}
