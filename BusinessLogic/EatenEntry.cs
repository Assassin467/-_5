using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace BusinessLogic
{
    public class EatenEntry
    {
        public Product Product { get; set; }
        public double WeightGrams { get; set; }
        public EatenEntry() { }
        public EatenEntry(Product product, double weightGrams)
        {
            Product = product;
            WeightGrams = weightGrams;
        }
        public override string ToString()
        {
            return $"{Product?.Name} — {WeightGrams} г";
        }
    }
}
