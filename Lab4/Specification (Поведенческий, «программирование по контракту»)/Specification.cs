namespace PatternSpecification
{
    internal class Specification
    {
        public class Product
        {
            public string Name { get; set; }
            public double Price { get; set; }
            public bool InStock { get; set; }
            public string Category { get; set; }
        }
        public interface ISpecification<T>
        {
            bool IsSatisfiedBy(T item);
        }
        public class PriceSpecification : ISpecification<Product>
        {
            public bool IsSatisfiedBy(Product product)
            {
                return product.Price < 10000;
            }
        }

        public class InStockSpecification : ISpecification<Product>
        {
            public bool IsSatisfiedBy(Product product)
            {
                return product.InStock;
            }
        }

        public class CategorySpecification : ISpecification<Product>
        {
            public bool IsSatisfiedBy(Product product)
            {
                return product.Category == "Laptop";
            }
        }
        public class AndSpecification<T> : ISpecification<T>
        {
            private readonly ISpecification<T> left;
            private readonly ISpecification<T> right;

            public AndSpecification(ISpecification<T> left, ISpecification<T> right)
            {
                this.left = left;
                this.right = right;
            }

            public bool IsSatisfiedBy(T item)
            {
                return left.IsSatisfiedBy(item) && right.IsSatisfiedBy(item);
            }
        }

    }
}
