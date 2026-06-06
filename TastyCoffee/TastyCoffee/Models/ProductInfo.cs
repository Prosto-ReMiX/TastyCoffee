using System;
using System.Collections.Generic;
using System.Text;

namespace TastyCoffee.Models
{
    public class ProductInfo
    {
        public string Description { get; set; }
        public string Country { get; set; }
        public string Processing { get; set; }
        public string Roast { get; set; }
        public int Density { get; set; }
        public int Acidity { get; set; }
        public List<string> Flavor { get; set; }
    }
}
