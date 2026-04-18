using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class PaymentUserB
    {
        public int OrderID { get; set; }
        public string Name { get; set; }
        public PaymentUserB(int OrderID, string Name)
        {
            this.OrderID = OrderID;
            this.Name = Name;
        }
    }
}
