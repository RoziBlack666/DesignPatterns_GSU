namespace PatternSpecification
{
    internal class Program
    {
        public static void Main()
        {
            Product product = new Product
            {
                Name = "Laptop",
                Price = 8000,
                InStock = true,
                Category = "Laptop"
            };

            ISpecification<Product> price = new PriceSpecification();
            ISpecification<Product> stock = new InStockSpecification();
            ISpecification<Product> category = new CategorySpecification();
            ISpecification<Product> specification = new AndSpecification<Product>(price, stock);

            specification = new AndSpecification<Product>(specification, category);

            bool result = specification.IsSatisfiedBy(product);

            Console.WriteLine($"Товар соответствует условиям: {result}");
            Console.ReadKey();
        }
    }
}
