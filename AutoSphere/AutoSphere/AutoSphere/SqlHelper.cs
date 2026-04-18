using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace AutoSphere
{
    internal class SqlHelper
    {
        public static string ConString = "Server=localhost;Uid=root;Pwd=123456789;Database=automobile;SslMode=None;AllowPublicKeyRetrieval=True;";
        public static void ExecuteDML(string dml)
        {
            MySqlConnection con = new MySqlConnection(ConString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand(dml, con);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public static DataTable GetDataTable(string dml)
        {
            MySqlConnection con = new MySqlConnection(ConString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand(dml, con);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            con.Close();
            return dataTable;
        }
        //
        //public static void ExecuteStoredProcedure(string procedureName, MySqlParameter[] parameters = null)
        //{
        //    using (MySqlConnection con = new MySqlConnection(ConString))
        //    {
        //        con.Open();
        //        using (MySqlCommand cmd = new MySqlCommand(procedureName, con))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            if (parameters != null)
        //            {
        //                cmd.Parameters.AddRange(parameters);
        //            }

        //            cmd.ExecuteNonQuery();
        //        }
        //    }
        //}

        // For executing stored procedures that return DataTable
        //public static DataTable ExecuteStoredProcedureQuery(string procedureName, MySqlParameter[] parameters = null)
        //{
        //    DataTable dt = new DataTable();

        //    using (MySqlConnection con = new MySqlConnection(ConString))
        //    {
        //        con.Open();
        //        using (MySqlCommand cmd = new MySqlCommand(procedureName, con))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            if (parameters != null)
        //            {
        //                cmd.Parameters.AddRange(parameters);
        //            }

        //            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
        //            {
        //                da.Fill(dt);
        //            }
        //        }
        //    }

        //    return dt;
        //}
        public static string ExecuteStoredProcedureWithResult(string procedureName, MySqlParameter[] parameters)
        {
            using (MySqlConnection con = new MySqlConnection(ConString))
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(procedureName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(parameters);

                    // Execute and read results
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader["Message"].ToString();
                        }
                    }
                }
            }
            return "No result returned from procedure";
        }
    }
}

