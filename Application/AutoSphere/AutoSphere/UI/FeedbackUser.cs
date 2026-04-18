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
    public partial class FeedbackUser : UserControl
    {
        public FeedbackUser()
        {
            InitializeComponent();
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(Name.Text) || String.IsNullOrWhiteSpace(Comment.Text) || Rating.SelectedItem == null)
            {
                MessageBox.Show("Please fill all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string name = Name.Text;
                string comment = Comment.Text;
                string rating = Rating.SelectedItem.ToString();
                FeedbackUserB feedback = new FeedbackUserB(name, comment, rating);
                string Msg = FeedbackUserD.Insert(feedback);
                MessageBox.Show(Msg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
