namespace Advanced_CSharp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
             {
                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 } };
            #region task01
            //var electronics = ProductSearch.SearchProducts(catalog, p => p.Category == "Electronics");
            //var cheapProducts = ProductSearch.SearchProducts(catalog, p => p.Price < 50);
            //var inStock = ProductSearch.SearchProducts(catalog, p => p.Stock > 0);
            //var affordableClothing = ProductSearch.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);


            //PrintResults("Electronics", electronics);
            //PrintResults("under $50", cheapProducts);
            //PrintResults("In Stock", inStock);
            //PrintResults("Clothing under $100", affordableClothing);
            #endregion

            #region task03
            #region 3.1
            //Console.WriteLine("\n--- Short Report ---");
            //PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            //Console.WriteLine("\n--- Detailed Report ---");
            //PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            //Console.WriteLine("\n--- Low Stock Alert ---");
            //PrintReport(catalog, p =>
            //{
            //    if (p.Stock < 20)
            //        Console.WriteLine($"ALERT: {p.Name} is low on stock ({p.Stock} left)");
            //});
            #endregion
            #region 3.2
            //Console.WriteLine("\n--- Summary List ---");
            //var summaryList = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            //foreach (var item in summaryList)
            //{
            //    Console.WriteLine(item);
            //}


            //Console.WriteLine("\n--- Price Labels ---");
            //var priceLabels = TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
            //for (int i = 0; i < catalog.Count; i++)
            //{
            //    Console.WriteLine($"{catalog[i].Name}: {priceLabels[i]}");
            //}
            #endregion
            #region 3.3
            // Predicate<T> is a built-in delegate that returns true/false.
            // We use it here because we only need to test a condition (Stock < 20).

            //var lowStockProducts = FilterProducts(catalog, p => p.Stock < 20);

            //Console.WriteLine("\n--- Low Stock Alert ---");
            //foreach (var p in lowStockProducts)
            //{
            //    Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            //}

            #endregion
            #endregion





        }

        static void PrintResults(string title, List<Product> products)
        {
            Console.WriteLine($"\n--- {title} ---");
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} - (Stock: {p.Stock})");
            }
        }
        static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var product in products)
            {
                action(product);
            }
        }
        static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transformer)
        {
            return products.Select(transformer).ToList();
        }

        static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new();
            foreach (var product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }




    }
}
