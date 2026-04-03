using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_CSharp2
{
    public static class ProductSearch
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            return products.Where(filter).ToList();
        }
    }
}
