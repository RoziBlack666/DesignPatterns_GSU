namespace CompositionPrincipleAsAlternativeToInheritance
{
    internal class Program
    {
        public static void Main()
        {
            IEngine gasEngine = new GasEngine();
            Car gasCar = new Car(gasEngine);
            gasCar.Start();
            Console.WriteLine();

            IEngine electricEngine = new ElectricEngine();
            Car electricCar = new Car(electricEngine);
            electricCar.Start();
            Console.WriteLine();

            IEngine hydrogenEngine = new HydrogenEngine();
            Car hydrogenCar = new Car(hydrogenEngine);
            hydrogenCar.Start();
            Console.ReadKey();
        }
    }
}
