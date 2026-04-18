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
    internal class SupplierD
    {
        public static string Insert(SupplierB supplier)
        {
            try
            {
                string Query = $"INSERT INTO supplier (name, contact_number, address) VALUES ('{supplier.Name}', '{supplier.Phone}', '{supplier.Address}');";
                SqlHelper.ExecuteDML(Query);
                return "Supplier's Data has Entered";
            }
            catch (Exception ex)
            {
                return "Data already exist";
            }
        }
        public static string Update(SupplierB supplier)
        {
            try
            {
                int id = SupplierID(supplier);
                string Query = $"UPDATE supplier SET name='{supplier.Name}, contact_number='{supplier.Phone}', address='{supplier.Address}' WHERE supplier_id = {id};";
                SqlHelper.ExecuteDML(Query);
                return "Supplier's Data has Updated";
            }
            catch (Exception ex)
            {
                return "Data Already Exist";
            }
        }
        public static string Delete(SupplierB supplier)
        {
            int id = SupplierID(supplier);
            string Query = $"DELETE FROM supplier WHERE supplier_id = {id};";
            SqlHelper.ExecuteDML(Query);
            return "Supplier's Data has Deleted";
        }
        public static DataTable View()
        {
            string Query = "SELECT name, contact_number, address FROM supplier";
            DataTable dt = SqlHelper.GetDataTable(Query);
            return dt;
        }
        public static int SupplierID(SupplierB supplier)
        {
            string Query = $"SELECT supplier_id FROM supplier WHERE name = '{supplier.Name}'";
            DataTable dt = SqlHelper.GetDataTable(Query);
            int id = int.Parse(dt.Rows[0]["supplier_id"].ToString());
            return id;
        }
    }
}
