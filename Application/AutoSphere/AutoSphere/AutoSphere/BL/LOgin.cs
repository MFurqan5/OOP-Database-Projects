using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class LOgin
    {
        public string Name { get; set; }
        public string Username {  get; set; }
        public string Password { get; set; }
        public string RoleName { get; set; }
        public string Email { get; set; }
        public string Phone {  get; set; }
        public LOgin() 
        {
        }
        public LOgin(string Username, string Password, string RoleName)
        {
            this.Username = Username;
            this.Password = Password;
            this.RoleName = RoleName;
        }
        public LOgin(string Name, string Username, string Password, string RoleName) : this(Username, Password, RoleName)
        {
            this.Name = Name;
        }
        public LOgin(string name, string username, string password, string rolename, string email, string phone) : this(name, username, password, rolename)
        {
            Email = email;
            Phone = phone;
        }
    }
}
