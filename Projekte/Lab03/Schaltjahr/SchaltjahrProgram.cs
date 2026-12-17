namespace Schaltjahr;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Gib das Jahr ein: ");
        var input = Console.ReadLine();
        var year = int.Parse(input);

        bool isDivisibleBy4 = year % 4 == 0;
        bool isDivisibleBy100 = year % 100 == 0;
        bool isDivisibleBy400 = year % 400 == 0;

        bool isLeapYear = true;

        if(!isDivisibleBy4)
        {
            isLeapYear = false;
        }
        else if (isDivisibleBy100)
        {
            isLeapYear = isDivisibleBy400;
        }

        if (isLeapYear)
        {
            Console.WriteLine($"{year} ist ein Schaltjahr.");
        }
        else
        {
            Console.WriteLine($"{year} ist kein Schaltjahr.");
        }
    }
}
