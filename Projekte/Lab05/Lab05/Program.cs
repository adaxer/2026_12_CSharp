
namespace Lab05;

internal class Program
{
    static void Main(string[] args)
    {
        bool calcAgain = true;
        while (calcAgain)
        {
            Console.Clear();
            Console.Write("Gib eine Zahl ein: ");
            string input = Console.ReadLine();
            double zahl1 = double.Parse(input);

            Console.Write("Gib eine weitere Zahl ein: ");
            input = Console.ReadLine();
            double zahl2 = double.Parse(input);

            Console.WriteLine("Wähle eine Rechenoperation aus:\n1. Addition\n2. Subtraktion\n3. Multiplikation\n4. Division");
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            RechenOperation operation = keyInfo.Key switch
            {
                ConsoleKey.D1 => RechenOperation.Addition,
                ConsoleKey.D2 => RechenOperation.Subtraktion,
                ConsoleKey.D3 => RechenOperation.Multiplikation,
                ConsoleKey.D4 => RechenOperation.Division,
                _ => RechenOperation.None
            };

            // Falls die Operation ungültig ist, wird eine Fehlermeldung ausgegeben und die Schleife fortgesetzt
            if(operation == RechenOperation.None)
            {
                Console.WriteLine("\nUngültige Auswahl.");
            }
            else
            {
                double result = Berechne(zahl1, zahl2, operation, out string symbol);
                Console.WriteLine($"\nDas Ergebnis der {operation} von {zahl1} {symbol} {zahl2} ist {result}.");
            }

            Console.WriteLine("\nMöchtest du eine weitere Berechnung durchführen? (j/n)");

            keyInfo = Console.ReadKey();
            calcAgain = keyInfo.Key == ConsoleKey.J || keyInfo.Key == ConsoleKey.Y;
        }
    }

    private static double Berechne(double zahl1, double zahl2, RechenOperation operation, out string symbol)
    {
        switch(operation)
        {
            case RechenOperation.Addition:
                symbol = "+";
                return zahl1 + zahl2;
            case RechenOperation.Subtraktion:
                symbol = "-";
                return zahl1 - zahl2;
            case RechenOperation.Multiplikation:
                symbol = "*";
                return zahl1 * zahl2;
            case RechenOperation.Division:
                symbol = "/";
                return zahl1 / zahl2;
            default:
                symbol = "?";
                return double.NaN;
        }
    }
}

enum RechenOperation
{
    None = 0,
    Addition = 1,
    Subtraktion = 2,
    Multiplikation = 3,
    Division = 4
}
