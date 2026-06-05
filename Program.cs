namespace GeometryApp;

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=============================");
            Console.WriteLine("   Kalkulator figur 2D");
            Console.WriteLine("=============================");
            Console.WriteLine("  1. Elipsa");
            Console.WriteLine("  2. Koło");
            Console.WriteLine("  0. Wyjście");
            Console.Write("Wybierz opcję: ");

            string? choice = Console.ReadLine();

            Shape? shape = choice switch
            {
                "1" => new Ellipse(),
                "2" => new Circle(),
                _ => null
            };

            if (choice == "0") { running = false; continue; }

            if (shape == null)
            {
                Console.WriteLine("Nieznana opcja, spróbuj ponownie.");
                continue;
            }

            shape.ReadData();
            shape.ProcessData();
            shape.ShowResults();
        }

        Console.WriteLine("Do widzenia!");
    }
}