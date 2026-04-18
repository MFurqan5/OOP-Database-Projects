using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class InventoryB
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public string Supplier {  get; set; }
        public double Cost { get; set; }
        public InventoryB(string Name, int Quantity, string Supplier, double Cost)
        {
            this.Name = Name;
            this.Quantity = Quantity;
            this.Supplier = Supplier;
            this.Cost = Cost;
        }
    }
}
