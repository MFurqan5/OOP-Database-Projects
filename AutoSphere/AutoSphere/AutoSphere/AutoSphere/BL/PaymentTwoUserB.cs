using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class PaymentTwoUserB
    {
        public string From {  get; set; }
        public string To { get; set; }
        public double Amount { get; set; }
        public PaymentTwoUserB(string From, string To, double Amount)
        {
            this.From = From;
            this.To = To;
            this.Amount = Amount;
        }
    }
}
