using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.Report
{
    internal class PaymentReport
    {
        public string client_name { get; set; }
        public int amount { get; set; }
        public string date { get; set; }
        public string payment_status { get; set; }
    }
}
