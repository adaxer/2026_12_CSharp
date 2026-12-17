using System;
using System.Collections.Generic;

namespace GenerischeListen;

class Program
{
    static void Main(string[] args)
    {
        //Deklaration und Initialisierung einer Liste von Strings
        System.Collections.Generic.List<string> Städteliste = new List<string>();

        //Hinzufügen von Listeneinträgen
        Städteliste.Add("Hamburg");
        Städteliste.Add("Berlin");
        Städteliste.Add("München");
        Städteliste.Add("Köln");
        Städteliste.Add("Düsseldorf");

        //Ausgabe der Länge der Liste
        Console.WriteLine(Städteliste.Count);

        //Ausgabe der 4. Listenposition
        Console.WriteLine(Städteliste[3]);

        //Manipulation der 5. Listenposition
        Städteliste[4] = "Dresden";
        Console.WriteLine(Städteliste[3]);

        //Schleife über die Liste
        foreach (var item in Städteliste)
        {
            Console.WriteLine(item);
        }

        //Löschen des Eintrags 'Köln' (Nachfolgende Einträge rücken nach oben)
        Städteliste.Remove("Köln");

        //Deklaration und Initialisierung eines Dictionarys (Key: String, Value: Int)
        Dictionary<string, int> Dict = new Dictionary<string, int>();

        //Hinzufügen von Dictionary-Einträgen
        Dict.Add("Hallo", 456);
        Dict.Add("Ahoj", 5);
        Dict.Add("Ciao", -78);
        Dict["Moin"]= 457;

        Dict["Ciao"] = 42;
        //Ausgabe des Eintrags mit Key 'Ciao'
        Console.WriteLine(Dict["Ciao"]);

        Predicate<string> containsELambda = (s) => s.Contains("ü")==true; 

        // Mathematik Funktion
        // f(x) = x*x
        // f(s) = contains(s, "e")

        var value = Städteliste.Find(containsE);
        value = Städteliste.Find(containsELambda);
        value = Städteliste.Find(s => s.ToUpper().StartsWith("D"));
    }

    public static bool containsE(string s)
    {
        return s.Contains("e");
    }
}
