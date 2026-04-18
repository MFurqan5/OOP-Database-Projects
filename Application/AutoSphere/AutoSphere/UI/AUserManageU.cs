using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AutoSphere.BL;

namespace AutoSphere.UI
{
    public partial class AUserManageU : UserControl
    {
        public AUserManageU()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            string query = "SELECT u.user_id, u.name, u.username, r.role_name FROM users u INNER JOIN roles r ON r.role_id = u.role_id WHERE u.name LIKE '!%'";

            DataTable dt = SqlHelper.GetDataTable(query);
            DataGrid.DataSource = dt;
            DataGrid.Columns["user_id"].Visible = false;

            if (DataGrid.Columns.Contains("Accept"))
                DataGrid.Columns.Remove("Accept");
            if (DataGrid.Columns.Contains("Reject"))
                DataGrid.Columns.Remove("Reject");

            DataGridViewButtonColumn acceptColumn = new DataGridViewButtonColumn();
            acceptColumn.Name = "Accept";
            acceptColumn.HeaderText = "Accept";
            acceptColumn.Text = "✓";
            acceptColumn.UseColumnTextForButtonValue = true;
            acceptColumn.DefaultCellStyle.BackColor = Color.LightGreen;
            DataGrid.Columns.Add(acceptColumn);

            DataGridViewButtonColumn rejectColumn = new DataGridViewButtonColumn();
            rejectColumn.Name = "Reject";
            rejectColumn.HeaderText = "Reject";
            rejectColumn.Text = "✗";
            rejectColumn.UseColumnTextForButtonValue = true;
            rejectColumn.DefaultCellStyle.BackColor = Color.LightCoral;
            DataGrid.Columns.Add(rejectColumn);

            DataGrid.Refresh();
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var column = DataGrid.Columns[e.ColumnIndex];
            var row = DataGrid.Rows[e.RowIndex];

            if (column.Name == "Accept" || column.Name == "Reject")
            {
                int userId = Convert.ToInt32(row.Cells["user_id"].Value);
                string currentName = row.Cells["name"].Value.ToString();

                if (column.Name == "Accept")
                {
                    string newName = currentName.Length > 1 ? currentName.Substring(1) : "";

                    string updateQuery = $"UPDATE users SET name = '{newName}' WHERE user_id = {userId}";
                    SqlHelper.ExecuteDML(updateQuery);

                    DataGrid.Rows.RemoveAt(e.RowIndex);
                    MessageBox.Show("Employee hired");
                }
                //else // Reject
                //{
                //    MessageBox.Show("User rejected (no changes made)");
                //}
            }
        }

        private void DataGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Optional: Add any additional formatting here
        }
    }
}