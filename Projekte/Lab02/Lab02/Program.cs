// Programm zur Berechnung der Geschwindigkeit in verschiedenen Einheiten
// Mit Unterstützung von Copilot kommentiert

internal class Program
{
    private static void Main(string[] args)
    {
        // Eingabe der gelaufenen/gefahrenen Distanz in Metern
        Console.Write("Entfernung in m: ");
        string input = Console.ReadLine();
        double distance = double.Parse(input);

        // Eingabe der Zeit (Stunden)
        Console.Write("Stunden: ");
        input = Console.ReadLine();
        double hours = double.Parse(input);

        // Eingabe der Zeit (Minuten)
        Console.Write("Minuten: ");
        input = Console.ReadLine();
        double minutes = double.Parse(input);

        // Eingabe der Zeit (Sekunden)
        Console.Write("Sekunden: ");
        input = Console.ReadLine();
        double seconds = double.Parse(input);

        // Umrechnung der Gesamtzeit in Sekunden und Berechnung der Geschwindigkeit in m/s
        double totalSeconds = hours * 3600 + minutes * 60 + seconds;
        double metersPerSecond = distance / totalSeconds;

        // Umrechnungen für km/h und mph
        double totalKilometers = distance / 1000;
        double totalHours = hours + minutes / 60 + seconds / 3600;
        double totalMiles = distance / 1609.34;

        // Ausgabe der berechneten Geschwindigkeiten, auf zwei Nachkommastellen gerundet
        Console.WriteLine("Meter/Sekunde: " + Math.Round(metersPerSecond, 2));
        Console.WriteLine("Kilometer/Stunde: " + Math.Round(totalKilometers / totalHours, 2));
        Console.WriteLine("Meilen/Stunde: " + Math.Round(totalMiles / totalHours, 2));

    }
}