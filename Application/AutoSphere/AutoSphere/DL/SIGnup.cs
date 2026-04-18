using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSphere.BL;
using Mysqlx.Crud;

namespace AutoSphere.DL
{
    internal class SIGnup
    {
        public static bool Check(SIgnup signup)
        {
            List<SIgnup> Users = users();
            foreach (SIgnup user in Users)
            {
                if (user.Username == signup.Username && BCrypt.Net.BCrypt.Verify(signup.Password, user.Password) && signup.Email == user.Email && signup.Phone == user.Phone)
                {
                    return true;
                }
            }
            return false;
        }
        public static List<SIgnup> users()
        {
            List<SIgnup> users = new List<SIgnup>();
            string Query = "SELECT name, username, password, email, phone, role_name FROM users AS u INNER JOIN roles AS r ON r.role_id=u.role_id;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            foreach (DataRow dr in dt.Rows)
            {
                SIgnup signup = new SIgnup(dr["name"].ToString(), dr["username"].ToString(), dr["password"].ToString(), dr["email"].ToString(), dr["phone"].ToString(), dr["role_name"].ToString());
                users.Add(signup);
            }
            return users;
        }
        public static bool Insert(SIgnup signup)
        {
            String Query = "";
            int id = ID(signup);
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(signup.Password);
            if(signup.Role == "Employee")
            {
                string Name = "!" + signup.Name;
                Query = $"INSERT INTO users(name, email, username, password, role_id, phone) VALUES ('{Name}','{signup.Email}', '{signup.Username}', '{hashedPassword}', {id}, '{signup.Phone}')";
            }
            else
            {
                Query = $"INSERT INTO users(name, email, username, password, role_id, phone) VALUES ('{signup.Name}','{signup.Email}', '{signup.Username}', '{hashedPassword}', {id}, '{signup.Phone}')";             
            }
            SqlHelper.ExecuteDML(Query);
            return true;
        }
        public static int ID(SIgnup signup)
        {
            string Query = $"SELECT role_id FROM roles WHERE role_name = '{signup.Role}'";
            DataTable dt = SqlHelper.GetDataTable(Query);
            int id = int.Parse(dt.Rows[0]["role_id"].ToString());
            return id;
        }
    }
}
