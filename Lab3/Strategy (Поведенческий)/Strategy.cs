namespace PatternStrategy
{
    internal class Strategy
    {
        public interface IDeliveryStrategy
        {
            double CalculateCost(double weight);
        }

        public class StandardDelivery : IDeliveryStrategy
        {
            public double CalculateCost(double weight)
            {
                return weight * 50;
            }
        }

        public class ExpressDelivery : IDeliveryStrategy
        {
            public double CalculateCost(double weight)
            {
                return weight * 100;
            }
        }

        public class CourierDelivery : IDeliveryStrategy
        {
            public double CalculateCost(double weight)
            {
                return weight * 150;
            }
        }

        public class Delivery
        {
            private IDeliveryStrategy strategy;

            public Delivery(IDeliveryStrategy strategy)
            {
                this.strategy = strategy;
            }

            public void SetStrategy(IDeliveryStrategy strategy)
            {
                this.strategy = strategy;
            }
            public void Calculate(double weight)
            {
                double cost = strategy.CalculateCost(weight);
                Console.WriteLine($"Стоимость доставки: {cost} рублей");
            }
        }
    }
}
