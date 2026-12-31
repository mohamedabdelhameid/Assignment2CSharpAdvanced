namespace Assignment2C_Advanced 
{ 
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } 
        public double Price { get; set; }
        public int Stock { get; set; }
    }
    
    class Program
    {
        // I used Func<Product, bool> because the condition takes a product and returns true or false. So I can send any filter without changing the method.
        static List<Product> SearchProducts(List<Product> products, Func<Product, bool> condition)
        {
            List<Product> result = new List<Product>();
    
            foreach (Product p in products)
            {
                if (condition(p))
                {
                    result.Add(p);
                }
            }
    
            return result;
        }
    
        // Helper method to print the search results (so I don't repeat the loop)
        static void PrintSearchResult(string title, List<Product> products)
        {
            Console.WriteLine($"--- {title} ---");
    
            foreach (Product p in products)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
            }
    
            Console.WriteLine();
        }
    
        // I used Action<Product> because printing does not return anything.
        static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product p in products)
            {
                action(p);
            }
        }
    
        // 3.2: I used Func<Product, string> because it takes a product and returns a new value (a string).
        static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();
    
            foreach (Product p in products)
            {
                result.Add(transform(p));
            }
    
            return result;
        }
    
        // I used Predicate<Product> because it is made for conditions: it takes a product and always returns bool.
        static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();
    
            foreach (Product p in products)
            {
                if (condition(p))
                {
                    result.Add(p);
                }
            }
    
            return result;
        }
    
        static void Main(string[] args)
        {
            List<Product> catalog = new List<Product>()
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
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            };
    
            PrintSearchResult("Electronics",
                SearchProducts(catalog, p => p.Category == "Electronics"));
    
            PrintSearchResult("Under $50",
                SearchProducts(catalog, p => p.Price < 50));
    
            PrintSearchResult("In Stock",
                SearchProducts(catalog, p => p.Stock > 0));
    
            PrintSearchResult("Clothing Under $100",
                SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));
    
            Console.WriteLine("--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine();
    
            Console.WriteLine("--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            Console.WriteLine();
    
            Console.WriteLine("--- Summary List ---");
            List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
    
            foreach (string item in summaries)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
    
            Console.WriteLine("--- Price Labels ---");
            List<string> labels = TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
    
            // labels has the same order as catalog, so I use the same index
            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
            }
            Console.WriteLine();
    
            Console.WriteLine("--- Low-Stock Alert ---");
            List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
    
            foreach (Product p in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }
        }
    }
}