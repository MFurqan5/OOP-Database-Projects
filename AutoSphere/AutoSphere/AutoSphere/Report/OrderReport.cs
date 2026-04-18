using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using MySql.Data.MySqlClient;

namespace AutoSphere.Report
{
    public partial class OrderReport : Form
    {
        public OrderReport()
        {
            InitializeComponent();

            this.Load += Form1_Load;
        }

        private void OrderReport_Load(object sender, EventArgs e)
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
    u.name AS client_name,
    o.order_id, o.order_date, o.quantity,
    l.value AS status
FROM `order` o
JOIN users u ON o.client_id = u.user_id
JOIN lookup l ON o.status_id = l.lookup_id
ORDER BY o.order_date DESC;";

            try
            {
                DataTable dt = SqlHelper.GetDataTable(query);

                ReportDataSource rds = new ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportEmbeddedResource = "AutoSphere.Report.Report2.rdlc";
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
