using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using MySql.Data.MySqlClient;

namespace AutoSphere.Report
{
    public partial class FeedbackReport : Form
    {
        public FeedbackReport()
        {
            InitializeComponent();

            this.Load += Form1_Load;
        }

        private void FeedbackReport_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadReport();
        }
        private void LoadReport()
        {
            string query = @"SELECT 
    f.feedback_id, u.name AS client_name,
    f.comment, l.value AS rating, f.date
FROM feedback f
JOIN users u ON f.client_id = u.user_id
JOIN lookup l ON f.rating_id = l.lookup_id
ORDER BY f.date DESC;";

            try
            {
                DataTable dt = SqlHelper.GetDataTable(query);

                ReportDataSource rds = new ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportEmbeddedResource = "AutoSphere.Report.Report7.rdlc";
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.RefreshReport();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("MySQL Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
