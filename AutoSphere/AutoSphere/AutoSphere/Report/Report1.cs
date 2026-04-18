using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer.Server;

namespace AutoSphere.Report
{
    internal class Report1
    {
        public string client_name {  get; set; }
        public int order_id { get; set; }
        public string order_date { get; set; }
        public int quantity { get; set; }
        public string status { get; set; }
    }
}
