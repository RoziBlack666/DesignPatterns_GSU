namespace PatternStrategy
{
    internal class Program
    {
        public static void Main()
        {
            Delivery delivery = new Delivery(new StandardDelivery());

            delivery.Calculate(5);
            delivery.SetStrategy(new ExpressDelivery());
            delivery.Calculate(5);
            delivery.SetStrategy(new CourierDelivery());
            delivery.Calculate(5);

            Console.ReadKey();
        }
    }
}
