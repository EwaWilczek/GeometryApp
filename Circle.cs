namespace GeometryApp;

public class Circle : Ellipse
{
    public override void ReadData()
    {
        double r = ReadPositiveDouble("Podaj promień r: ");
        _a = r;
        _b = r;
    }

    public override void ShowResults()
    {
        Console.WriteLine($"\n--- Wyniki dla Koła ---");
        Console.WriteLine($"  Promień = {_a:F2}");
        Console.WriteLine($"  Pole    = {Math.PI * _a * _b:F2}");
        Console.WriteLine($"  Obwód   = {2 * Math.PI * _a:F2}");
    }
}