using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using AutoSphere.BL;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AutoSphere.DL
{
    internal class LOGin
    {
        public static string Check(LOgin login, ref bool IsLogin, ref CustomerCredentials credentials)
        {
            List<LOgin> Users = users();
            foreach (LOgin user in Users)
            {
                if (user.Username == login.Username && BCrypt.Net.BCrypt.Verify(login.Password, user.Password) && user.RoleName==login.RoleName)
                {
                    if (user.Name[0] == '!')
                    {
                        return "You are not hired Yet!!!";
                    }
                    else
                    {
                        credentials = new CustomerCredentials(user.Name, user.Username, user.Password, user.Email, user.Phone);
                        IsLogin = true;
                        return "Login Successfully";
                    }
                }
            }
            IsLogin = false;
            return "User Not Found";
        }
        public static List<LOgin> users()
        {
            List<LOgin> users = new List<LOgin>();
            string Query = "SELECT name, username, password, email, phone, role_name FROM users AS u INNER JOIN roles AS r ON r.role_id=u.role_id;";
            DataTable dt = SqlHelper.GetDataTable(Query);
            foreach (DataRow dr in dt.Rows)
            {
                LOgin login = new LOgin(dr["name"].ToString(), dr["username"].ToString(), dr["password"].ToString(), dr["role_name"].ToString(), dr["email"].ToString(), dr["phone"].ToString());
                users.Add(login);
            }
            return users;
        }
        public static LOgin MakeObject(string UserName, string PassWord, string role)
        {
            LOgin login = new LOgin();
            if (role == "Admin")
            {
                login = new UserAdmin(UserName, PassWord, role);
            }
            else if (role == "Employee")
            {
                login = new UserEmplo(UserName, PassWord, role);
            }
            else if (role == "Customer")
            {
                login = new UserCust(UserName, PassWord, role);
            }
            return login;
        }
    }
}
