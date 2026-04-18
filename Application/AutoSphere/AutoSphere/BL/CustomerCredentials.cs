using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class CustomerCredentials
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Phone {  get; set; }
        public static List<CustomerCredentials> Credentials { get; set; } = new List<CustomerCredentials>();//
        
        public CustomerCredentials()
        {
        }
        public CustomerCredentials(string name, string Username, string Password, string email, string phone)
        {
            Name = name;
            Email = email;
            this.Username = Username;
            this.Password = Password;
            Phone = phone;
        }
        public static void Object(CustomerCredentials customer)
        {
            Credentials.Insert(0, customer);
        }
    }
}
