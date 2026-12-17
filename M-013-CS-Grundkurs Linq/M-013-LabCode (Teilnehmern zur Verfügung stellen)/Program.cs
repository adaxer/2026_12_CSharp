using System.Diagnostics;
using System.Text.Json;

namespace M012;

internal class Program
{
    static void Main(string[] args)
    {
        #region File lesen
        string readJson = File.ReadAllText(@"..\..\..\Personen.json");
        List<Person> personen = JsonSerializer.Deserialize<List<Person>>(readJson)!;
        #endregion

        //Hier eigenen Code schreiben
        var agedAsStrings = personen.Where(p => p.Alter >= 60).Select(p => $"{p.Vorname} {p.Nachname} ({p.Alter})").ToList();

        var agedAsAnonymous = personen.Where(p => p.Alter >= 60).Select(p => new {p.Vorname, p.Nachname, p.Alter }).ToList();
        foreach (var p in agedAsAnonymous)
        {
            Console.WriteLine($"{p.Vorname} {p.Nachname} ({p.Alter})");
        }

        var agedSql = from person in personen
                      where person.Alter >= 60
                      select new { person.Vorname, person.Alter };

        //aged.Print();

        var riches = personen.Where(p => p.Job.Gehalt > 5000).Select(p => p.ID).ToList();

        var jobsSalaries = personen.OrderBy(p => p.Job.Titel).ThenBy(p => p.Job.Gehalt).ToList();

        var longPrenames = personen.Where(p => p.Vorname.Length > 10).Select(p => p.Vorname).ToList();

        var swSalary = personen
            .Where(p => p.Job.Titel.Contains("Software"))
            .Select(p => p.Job.Gehalt)
            .Average();

        var oldGoodSalary = personen.Where(p => p.Alter > 50).All(p => p.Job.Gehalt * 12 > 25000);

        // Häufigstes Hobby
        var allHobbies = personen
            .SelectMany(p => p.Hobbies)
            .GroupBy(h => h).ToList()
            .OrderByDescending(g => g.Count())
            .Select(g=>new {g.Key, Count=g.ToList().Count})
            .ToList();

        foreach (var hobby in allHobbies)
        {
            Console.WriteLine($"Hobby {hobby.Key} gibt es {hobby.Count} mal");
        }

        // ...
        personen.GroupBy(p => p.Job.Titel)
                           .Select(g => new KeyValuePair<string, List<Person>>(g.Key, g.OrderByDescending(h => h.Job.Gehalt).Take(3).ToList()))
                           .ToDictionary(k => k.Key, v => v.Value)
                           .Print();
    }

}

public static class LinqExtensions
{
    public static void Print(this IDictionary<string, List<Person>> collection)
    {
        Console.WriteLine("Top-Verdiener nach Berufsgruppe:");
        foreach (var item in collection)
        {
            Console.WriteLine(item.Key);
            foreach (var person in item.Value)
            {
                Console.WriteLine($"  {person.Vorname} {person.Nachname}\t{person.Job.Gehalt}");
            }
        }
    }
    public static void Print(this List<Person> collection)
    {
        foreach (var person in collection)
        {
            Console.WriteLine($"  {person.Vorname} {person.Nachname}\t{person.Job.Gehalt}");
        }
    }
}

///////////////////////////////////////////////////////////////////////////////

[DebuggerDisplay("Person - ID: {ID}, Vorname: {Vorname}, Nachname: {Nachname}, GebDat: {Geburtsdatum.ToString(\"yyyy.MM.dd\")}, Alter: {Alter}, " +
    "Jobtitel: {Job.Titel}, Gehalt: {Job.Gehalt}, Einstellungsdatum: {Job.Einstellungsdatum.ToString(\"yyyy.MM.dd\")}")]
public record Person(int ID, string Vorname, string Nachname, DateTime Geburtsdatum, int Alter, Beruf Job, List<string> Hobbies);

public record Beruf(string Titel, int Gehalt, DateTime Einstellungsdatum);

///////////////////////////////////////////////////////////////////////////////