namespace ShapeFactory
{
    class Program
    {
        static void Main(string[] args)
        {
            Shape circle = ShapeFactory.CreateShape("circle");
            Shape square = ShapeFactory.CreateShape("square");
            Shape triangle = ShapeFactory.CreateShape("triangle");

            circle.Draw();
            Console.WriteLine($"Площадь: {circle.GetArea():F2}");
            Console.WriteLine();

            square.Draw();
            Console.WriteLine($"Площадь: {square.GetArea():F2}");
            Console.WriteLine();

            triangle.Draw();
            Console.WriteLine($"Площадь: {triangle.GetArea():F2}");
            Console.ReadKey();
        }
    }
}
