//Mittels EXCEPTION-HANDLING werden Laufzeitfehler kommuniziert und verwaltet
using System.Diagnostics;

namespace ExceptionHandling;


class Program
{
    static void Main(string[] args)
    {
        try
        {
            MakeError();
        }
        catch(Exception ex)
        {
            ;
        }

        //int i = 10_000;
        Console.WriteLine("Bitte eine Zahl eingeben. ");
        string eingabe = Console.ReadLine();

        //Im TRY-Block steht der Code, welcher potenziell Fehler produzieren kann
        try
        {
            int zahl = int.Parse(eingabe); //int.Parse kann diverse verschiedene Exceptions werfen

            if (zahl == 0)
            {
                //Mittels THROW werden Exceptions manuell geworfen
                throw new MeineException();
            }

            //Der Wurf einer Exception verhindert die weitere Ausführung des Try-Blocks
            Console.WriteLine("Ende Try");
        }
        //Die CATCH-Blöcke fangen die jeweiligen Exceptions ab und sollen diese bearbeiten
        catch (FormatException ex)
        {
            Console.WriteLine("Du musst eine Zahl eingeben. " + ex.Message);
        }
        catch (OverflowException ex)
        {
            Console.WriteLine("Deine Zahl ist zu groß/zu klein. " + ex.Message);
        }
        catch (MeineException ex)
        {
            Console.WriteLine("Gib keine Null ein! " + ex.Message);
            throw;
        }
        //Allgemeine Catch-Blöcke fangen jede Excpetion ab (es gilt der Polymorphismus)
        catch (Exception ex)
        {
            Console.WriteLine("Ein unbekannter Fehler ist aufgetreten.");
        }
        //Der optinale FINALLY-Block wird in jedem Fall immer ausgeführt
        finally
        {
            Console.WriteLine("Wird immer ausgeführt");
        }

        Console.WriteLine("Hier geht das eigentliche Programm weiter");
    }

    static void MakeError()
    {
        try
        {
            throw new MeineException();
        }
        catch(MeineException ex)
        {
            // Mindestens das: auf keinen fall leerer catch
            Trace.TraceError("Fehler in MakeError", ex);

            // auch das nicht
            // Console.WriteLine("Meine Exception");

            // Auch das nicht - informationen gehen verloren
            throw new Exception("MakeError failed");

            // Sondern das
            //throw;
        }
    }
}

//Eigene Exceptions müssen von der Klasse Exception erben, damit diese Mechanik verwendet werden kann
class MeineException : Exception
{
    public MeineException() : base("Dies ist mein Fehler")
    {

    }
}
