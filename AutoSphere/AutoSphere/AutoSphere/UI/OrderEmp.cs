using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AutoSphere.BL;

namespace AutoSphere.UI
{
    public partial class OrderEmp : UserControl
    {
        public OrderEmp()
        {
            InitializeComponent();
            LoadOrderData();
            this.DataGrid.CellContentClick += new DataGridViewCellEventHandler(this.DataGrid_CellContentClick);
        }

        private void LoadOrderData()
        {
            string query = @"
                SELECT 
                    o.order_id,
                    u.name AS client_name,
                    v.name AS vehicle_name,
                    v.model,
                    o.quantity,
                    o.order_date,
                    lo.value AS order_status,
                    lp.value AS payment_status
                FROM `order` o
                INNER JOIN users u ON o.client_id = u.user_id
                INNER JOIN vehicle v ON o.vehicle_id = v.vehicle_id
                INNER JOIN lookup lo ON o.status_id = lo.lookup_id
                INNER JOIN payment p ON o.order_id = p.order_id
                INNER JOIN lookup lp ON p.status_id = lp.lookup_id
                WHERE lo.`type` = 'order_status' AND lo.`value` = 'Pending';";

            DataTable dt = SqlHelper.GetDataTable(query);
            DataGrid.DataSource = dt;

            DataGrid.Columns["order_id"].Visible = false;

            // Remove existing Complete button if already added
            if (DataGrid.Columns.Contains("Complete"))
                DataGrid.Columns.Remove("Complete");

            DataGridViewButtonColumn completeBtn = new DataGridViewButtonColumn
            {
                Name = "Complete",
                HeaderText = "Action",
                Text = "Complete",
                UseColumnTextForButtonValue = true,
                DefaultCellStyle = { BackColor = Color.LightBlue }
            };
            DataGrid.Columns.Add(completeBtn);

            DataGrid.Refresh();
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                var column = DataGrid.Columns[e.ColumnIndex];
                var row = DataGrid.Rows[e.RowIndex];

                if (column.Name == "Complete")
                {
                    int orderId = Convert.ToInt32(row.Cells["order_id"].Value);
                    string paymentStatus = row.Cells["payment_status"].Value.ToString();

                    // Step 1: Check if payment is Paid
                    if (paymentStatus != "Paid")
                    {
                        MessageBox.Show("Cannot complete order. Payment is still pending.", "Payment Pending", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Step 2: Get lookup_id for 'Completed'
                    string statusQuery = "SELECT lookup_id FROM lookup WHERE `type` = 'order_status' AND `value` = 'Completed';";
                    DataTable dtStatus = SqlHelper.GetDataTable(statusQuery);

                    if (dtStatus.Rows.Count > 0)
                    {
                        int completedStatusId = Convert.ToInt32(dtStatus.Rows[0]["lookup_id"]);

                        // Step 3: Update the order status to Completed
                        string updateOrderQuery = $@"
                            UPDATE `order`
                            SET status_id = {completedStatusId}
                            WHERE order_id = {orderId};";

                        SqlHelper.ExecuteDML(updateOrderQuery);

                        MessageBox.Show("Order marked as completed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Step 4: Remove from grid
                        DataGrid.Rows.RemoveAt(e.RowIndex);
                    }
                    else
                    {
                        MessageBox.Show("Lookup for 'Completed' status not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
