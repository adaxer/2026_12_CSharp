namespace Lab04;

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

            RechenOperation operation = RechenOperation.None;
            double result = 0.0;
            bool isOperation = true;

            switch (keyInfo.Key)
            {
                case ConsoleKey.D1:
                    operation = RechenOperation.Addition;
                    result = zahl1 + zahl2;
                    break;
                case ConsoleKey.D2:
                    operation = RechenOperation.Subtraktion;
                    result = zahl1 - zahl2;
                    break;
                case ConsoleKey.D3:
                    operation = RechenOperation.Multiplikation;
                    result = zahl1 * zahl2;
                    break;
                case ConsoleKey.D4:
                    operation = RechenOperation.Division;
                    result = zahl1 / zahl2;
                    break;
                default:
                    Console.WriteLine("\nUngültige Auswahl.");
                    isOperation = false;
                    return;
            }
            if (isOperation)
            {
                Console.WriteLine($"\nDas Ergebnis der {operation} von {zahl1} und {zahl2} ist {result}.");
            }

            Console.WriteLine("\nMöchtest du eine weitere Berechnung durchführen? (j/n)"); 
            
            keyInfo = Console.ReadKey();
            calcAgain = keyInfo.Key == ConsoleKey.J || keyInfo.Key == ConsoleKey.Y;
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

enum Season
{
    Spring = 1, 
    Summer,
    Autumn,
    Winter
}
