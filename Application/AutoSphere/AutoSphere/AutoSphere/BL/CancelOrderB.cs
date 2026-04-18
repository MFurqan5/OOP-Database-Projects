using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class CancelOrderB
    {
        public int OrderID { get; set; }
        public string Name { get; set; }
        public CancelOrderB(int OrderID, string Name) 
        {
            this.OrderID = OrderID;
            this.Name = Name;
        }
    }
}
