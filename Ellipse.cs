namespace GeometryApp;

public class Ellipse : Shape
{
    protected double _a;
    protected double _b;

    private double _area;
    private double _perimeter;

    public override void ReadData()
    {
        _a = ReadPositiveDouble("Podaj półoś a: ");
        _b = ReadPositiveDouble("Podaj półoś b: ");
    }

    public override void ProcessData()
    {
        _area = Math.PI * _a * _b;
        _perimeter = Math.PI * (3 * (_a + _b) - Math.Sqrt((3 * _a + _b) * (_a + 3 * _b)));
    }

    public override void ShowResults()
    {
        Console.WriteLine($"\n--- Wyniki dla Elipsy ---");
        Console.WriteLine($"  Półoś a = {_a:F2}");
        Console.WriteLine($"  Półoś b = {_b:F2}");
        Console.WriteLine($"  Pole    = {_area:F2}");
        Console.WriteLine($"  Obwód   = {_perimeter:F2}");
    }

    protected static double ReadPositiveDouble(string prompt)
    {
        double value;
        do
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!double.TryParse(input, out value) || value <= 0)
                Console.WriteLine("  Błąd: podaj liczbę większą od zera.");
        } while (value <= 0);
        return value;
    }
}