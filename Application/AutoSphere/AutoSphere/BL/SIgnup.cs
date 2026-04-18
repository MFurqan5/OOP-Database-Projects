using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class SIgnup
    {
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public SIgnup(string Name, string Username,  string Password, string Email, string Phone, string Role)
        {
            this.Name = Name;
            this.Username = Username;
            this.Password = Password;
            this.Email = Email;
            this.Phone = Phone;
            this.Role = Role;
        }
    }
}
