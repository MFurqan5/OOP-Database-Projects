using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class PartRequesEmpB
    {
        public int ID { get; set; }
        public int Quantity { get; set; }
        public PartRequesEmpB(int ID, int Quantity)
        {
            this.ID = ID;
            this.Quantity = Quantity;
        }
    }
}
