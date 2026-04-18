using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class PlaceOrderB
    {
        public string Name { get; set; }
        public string Model { get; set; }
        public int Quantity { get; set; }
        public PlaceOrderB(string Name, string Model, int Quantity)
        {
            this.Name = Name;
            this.Model = Model;
            this.Quantity = Quantity;
        }
    }
}
