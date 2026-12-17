using System.Runtime.ConstrainedExecution;

namespace Mini_Lotto;

internal class LottoProgram
{
    static void Main(string[] args)
    {
        int[] lottoNumbers = [10, 44, 67, 73, 99];

        Console.Write("Gib deinen Tipp ab: ");
        int userTip = int.Parse(Console.ReadLine());
        if(lottoNumbers.Contains(userTip))
        {
            Console.WriteLine("Glückwunsch!! Du hast eine der funf Gewinnzahlen getippt");
        }
        else
        {
            Console.WriteLine("Leider kein Treffer. Viel Glück beim nächsten Mal!");
        }
    }
}
