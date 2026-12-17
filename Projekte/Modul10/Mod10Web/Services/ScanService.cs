namespace Mod10Web.Services;

public class ScanService : IScanService
{
    /// <summary>
    /// Ruft den installierten Virenscanner auf und scannt auf Viren
    /// </summary>
    /// <returns>True, wenn kein Virus identifiziert</returns>
    public bool CheckIntegrity()
    {
        // Virenscanner rufen für Ergebnis
        // bool result  = McAffee.ScanSystem() == false;

        // Hier - zufälliges ergebnis
        var number = Random.Shared.Next(int.MaxValue);

        bool result = number % 2 == 0;
        return result;
    }
}
