using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AutoSphere.DL;

namespace AutoSphere.UI
{
    public partial class PartRequestAdmin : UserControl
    {
        public PartRequestAdmin()
        {
            InitializeComponent();
            LoadPartRequests();
        }

        private void LoadPartRequests()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.request_id, 
                        u.name AS employee_name, 
                        i.part_name, 
                        p.quantity, 
                        p.date_requested, 
                        l.value AS status
                    FROM part_request AS p
                    INNER JOIN users AS u ON p.employee_id = u.user_id
                    INNER JOIN inventory AS i ON i.part_id = p.part_id
                    INNER JOIN lookup AS l ON l.lookup_id = p.status_id
                    WHERE l.lookup_id = p.status_id;";

                DataTable dt = SqlHelper.GetDataTable(query);
                DataGrid.DataSource = dt;

                // Hide internal ID
                if (DataGrid.Columns.Contains("request_id"))
                    DataGrid.Columns["request_id"].Visible = false;

                // Remove previous Approve button column if it exists
                if (DataGrid.Columns.Contains("Approve"))
                    DataGrid.Columns.Remove("Approve");

                // Add new Approve button
                DataGridViewButtonColumn approveColumn = new DataGridViewButtonColumn
                {
                    Name = "Approve",
                    HeaderText = "Action",
                    Text = "Approve",
                    UseColumnTextForButtonValue = true,
                    DefaultCellStyle = { BackColor = Color.LightGreen }
                };

                DataGrid.Columns.Add(approveColumn);
                DataGrid.Refresh();
            }
            catch
            {
                MessageBox.Show("Error loading part requests", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var column = DataGrid.Columns[e.ColumnIndex];

            if (column.Name == "Approve")
            {
                try
                {
                    var row = DataGrid.Rows[e.RowIndex];
                    int requestId = Convert.ToInt32(row.Cells["request_id"].Value);

                    string lookupQuery = "SELECT lookup_id FROM lookup WHERE type = 'request_status' AND value = 'Approved';";
                    DataTable lookupTable = SqlHelper.GetDataTable(lookupQuery);

                    if (lookupTable.Rows.Count == 0)
                    {
                        MessageBox.Show("Approved status not found in lookup table.", "Lookup Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int approvedStatusId = Convert.ToInt32(lookupTable.Rows[0]["lookup_id"]);

                    string updateQuery = $"UPDATE part_request SET status_id = {approvedStatusId} WHERE request_id = {requestId}";
                    SqlHelper.ExecuteDML(updateQuery);

                    string deleteQuery = $"DELETE FROM part_request WHERE request_id = {requestId}";
                    SqlHelper.ExecuteDML(deleteQuery);

                    MessageBox.Show("Part request approved successfully.");

                    LoadPartRequests(); // refresh the grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error approving request: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
