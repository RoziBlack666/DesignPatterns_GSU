namespace CompositionPrincipleAsAlternativeToInheritance
{
    internal class Principle
    {
        public interface IEngine
        {
            void Start();
        }

        public class GasEngine : IEngine
        {
            public void Start()
            {
                Console.WriteLine("Бензиновый двигатель запущен");
            }
        }

        public class ElectricEngine : IEngine
        {
            public void Start()
            {
                Console.WriteLine("Электрический двигатель запущен");
            }
        }

        public class HydrogenEngine : IEngine
        {
            public void Start()
            {
                Console.WriteLine("Водородный двигатель запущен");
            }
        }

        public class Car
        {
            private readonly IEngine engine;

            public Car(IEngine engine)
            {
                this.engine = engine;
            }

            public void Start()
            {
                engine.Start();
                Console.WriteLine("Автомобиль готов к движению");
            }
        }
    }
}
