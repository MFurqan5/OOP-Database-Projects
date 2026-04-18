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

namespace AutoSphere.UI
{
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
            login.Location = this.Location;
        }

        private void ShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowPassword.Checked == true)
            {
                password.PasswordChar = '\0';
            }
            else
            {
                password.PasswordChar = '*';
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(password.Text) || string.IsNullOrWhiteSpace(email.Text) || string.IsNullOrEmpty(phone.Text) || role.SelectedItem == null)
                {
                    MessageBox.Show("Please Fill All Fields Carefully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    SIgnup signup = new SIgnup(name.Text, username.Text, password.Text, email.Text, phone.Text, role.SelectedItem.ToString());
                    bool IsExist = SIGnup.Check(signup);
                    if (IsExist)
                    {
                        MessageBox.Show("User Already Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    else
                    {
                        bool IsSuccessful = SIGnup.Insert(signup);
                        if (IsSuccessful)
                        {
                            MessageBox.Show("Signup Successully", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            Login login = new Login();
                            login.Show();
                            login.Location = this.Location;
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("Input is not in Correct Format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
