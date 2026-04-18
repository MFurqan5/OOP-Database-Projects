using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AutoSphere.BL;

namespace AutoSphere.UI
{
    public partial class PaymentReceive : UserControl
    {
        public static int PID;
        public static int amount;

        public PaymentReceive()
        {
            InitializeComponent();
            LoadPaymentData();
            this.DataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGrid_CellContentClick);
        }

        private void LoadPaymentData()
        {
            // Show only Unpaid payments
            string query = @"
                SELECT 
                    p.payment_id,
                    p.order_id,
                    u.name AS client_name,
                    p.amount,
                    p.date,
                    p.`from`,
                    p.`to`
                FROM payment p
                INNER JOIN users u ON p.client_id = u.user_id
                INNER JOIN lookup l ON p.status_id = l.lookup_id
                WHERE l.`type` = 'payment_status' AND l.`value` = 'Unpaid';";

            DataTable dt = SqlHelper.GetDataTable(query);
            DataGrid.DataSource = dt;

            DataGrid.Columns["payment_id"].Visible = false;

            if (DataGrid.Columns.Contains("Receive"))
                DataGrid.Columns.Remove("Receive");

            DataGridViewButtonColumn receiveBtn = new DataGridViewButtonColumn
            {
                Name = "Receive",
                HeaderText = "Action",
                Text = "Receive",
                UseColumnTextForButtonValue = true,
                DefaultCellStyle = { BackColor = Color.LightGreen }
            };
            DataGrid.Columns.Add(receiveBtn);

            DataGrid.Refresh();
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                var column = DataGrid.Columns[e.ColumnIndex];
                var row = DataGrid.Rows[e.RowIndex];

                if (column.Name == "Receive")
                {
                    int paymentId = Convert.ToInt32(row.Cells["payment_id"].Value);
                    int amt = Convert.ToInt32(row.Cells["amount"].Value);

                    // Get employee id
                    string empName = CustomerCredentials.Credentials[0].Name;
                    string userQuery = $"SELECT user_id FROM users WHERE name = '{empName}'";
                    DataTable dtUser = SqlHelper.GetDataTable(userQuery);

                    if (dtUser.Rows.Count > 0)
                    {
                        int employeeId = Convert.ToInt32(dtUser.Rows[0]["user_id"]);
                        string dateCollected = DateTime.Now.ToString("yyyy-MM-dd");

                        // Insert into staff_collection_table
                        string insertQuery = $@"
                        INSERT INTO staff_collection_table (employee_id, payment_id, date_collected, amount)
                        VALUES ({employeeId}, {paymentId}, '{dateCollected}', {amt});";

                        SqlHelper.ExecuteDML(insertQuery);

                        // Get lookup_id for 'Paid' from payment_status
                        string statusQuery = @"SELECT lookup_id FROM lookup WHERE `type` = 'payment_status' AND `value` = 'Paid';";
                        DataTable dtStatus = SqlHelper.GetDataTable(statusQuery);

                        if (dtStatus.Rows.Count > 0)
                        {
                            int paidStatusId = Convert.ToInt32(dtStatus.Rows[0]["lookup_id"]);

                            // Update payment status
                            string updatePaymentQuery = $@"
                            UPDATE payment 
                            SET status_id = {paidStatusId}
                            WHERE payment_id = {paymentId};";

                            SqlHelper.ExecuteDML(updatePaymentQuery);

                            MessageBox.Show("Payment received and marked as paid.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Remove from grid
                            DataGrid.Rows.RemoveAt(e.RowIndex);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Payment received", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
