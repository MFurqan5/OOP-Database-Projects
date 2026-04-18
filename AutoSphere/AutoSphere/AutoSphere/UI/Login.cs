using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoSphere.BL;
using AutoSphere.DL;
using AutoSphere.UI;

namespace AutoSphere
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string UserName = Username.Text;
            string PassWord = Password.Text;
            string role = Role.SelectedItem.ToString();
            bool IsLogin = false;

            LOgin login = LOGin.MakeObject(UserName, PassWord, role);
            
            CustomerCredentials credentials = new CustomerCredentials();//error
            string Message = LOGin.Check(login, ref IsLogin, ref credentials);

            if (IsLogin)
            {
                if(role == "Admin")
                {
                    IDashboard dashboard = new UserAdmin();
                    dashboard.ShowMessage();

                    this.Hide();
                    Admin admin = new Admin();
                    admin.Show();
                    admin.Location = this.Location;
                }
                else if(role == "Employee")
                {
                    CustomerCredentials.Object(credentials);

                    IDashboard dashboard = new UserEmplo();
                    dashboard.ShowMessage();

                    this.Hide();
                    Employee employe = new Employee();
                    employe.Show();
                    employe.Location = this.Location;
                }
                else if(role == "Customer")
                {

                    CustomerCredentials.Object(credentials);

                    IDashboard dashboard = new UserCust();
                    dashboard.ShowMessage();

                    this.Hide();
                    Customer customer = new Customer();
                    customer.Show();
                    customer.Location = this.Location;
                }
                
                
            }
            else
            {
                MessageBox.Show(Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(ShowPassword.Checked)
            {
                Password.PasswordChar = '\0';
            }
            else
            {
                Password.PasswordChar = '*';
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Signup signup = new Signup();
            signup.Show();
            signup.Location = this.Location;
        }
    }
}
