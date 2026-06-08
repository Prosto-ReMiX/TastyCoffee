using System;
using System.Collections.Generic;
using System.Text;

namespace TastyCoffee.Models
{
    public enum ProcessingMethod
    {
        натуральный,
        мытый,
        смесь,
        хани
    }
    public enum DegreeOfRoasting
    {
        Светлая,
        Средняя,
        Tемная
    }
    public class ProductInfo
    {
        public string Description { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public ProcessingMethod Processing { get; set; }
        public DegreeOfRoasting Roasting { get; set; }

        /// <summary>
        /// Плотность кофе
        /// </summary>
        public int Density { get; set; }
        /// <summary>
        /// кислотность
        /// </summary>
        public int Acidity { get; set; }
        public List<string> Flavor { get; set; } = new List<string>();
    }
}
