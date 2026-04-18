using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoSphere.BL;
using AutoSphere.UI;

namespace AutoSphere.DL
{
    internal class PaymentTwoUserD
    {
        public static string Insert(PaymentTwoUserB payment)
        {
            try
            {
                int OID = PaymentUser.OID;
                int CID = Customer(payment);
                int SID = Status(payment);
                string Date = DateTime.Now.Date.ToString("yyyy-MM-dd");
                string Query = $"INSERT INTO payment (order_id, client_id, amount, date, status_id, `from`, `to`) VALUES ({OID}, {CID}, {payment.Amount}, '{Date}', {SID}, '{payment.From}', '{payment.To}');";
                SqlHelper.ExecuteDML(Query);
                return "Payment is Pending";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return "Database Error";
            }
        }
        public static int Customer(PaymentTwoUserB payment)
        {
            try
            {
                string Query = $"SELECT user_id FROM users WHERE (name = '{CustomerCredentials.Credentials[0].Name}');";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["user_id"].ToString());
                return id;
            }
            catch
            {
                return 0;
            }
        }
        public static int Status(PaymentTwoUserB payment)
        {
            try
            {
                string Query = $"SELECT lookup_id FROM lookup WHERE (type = 'payment_status' AND value = 'Unpaid');";
                DataTable dt = SqlHelper.GetDataTable(Query);
                int id = int.Parse(dt.Rows[0]["lookup_id"].ToString());
                return id;
            }
            catch
            {
                return 0;
            }
        }
    }
}
