using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSphere.BL
{
    internal class VehicleB
    {
        public string Name { get; set; }
        public string Model { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public int Stock { get; set; }
        public VehicleB(string Name, string Model, double Price, string Category, int Stock)
        {
            this.Name = Name;
            this.Model = Model;
            this.Price = Price;
            this.Category = Category;
            this.Stock = Stock;
        }
    }
}
