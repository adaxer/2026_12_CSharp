using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP;

//KLASSEN sind Vorlagen für Objekte. Sie bestimmen Eigenschaften und Funktionen dieser.
public class Lebewesen //zur Verwendung vgl. Program.cs
{
    #region Felder und Eigenschaften
    //FELDER (Membervariablen) sind die Variablen einzelner Objekte, welche die Zustände dieser Objekte definieren
    private string name = "<none>";
    //EIGENSCHAFTEN (Properties) definieren mittels Getter/Setter den Lese-/Schreibzugriff für jeweils ein Feld.
    ///In den Eigenschaften können bestimmte Bedingungen für das Lesen und Schreiben der Felder gesetzt werden, sowie der Zugriff
    ///für Lesen und Schreiben einzeln angepasst werden
    //Snippet: propfull
    public string Name
    {
        get { return name; }
        set
        {
            //Das Schlüsselwort VALUE beschreibt in einer Set-Methode den übergebenen Wert
            if (value.Length > 0)
                name = value;
        }
    }

    //Wird in einer Eigenschaft keine Spezifizierung angegeben, generiert das Programm das entsprechende Feld unsichtbar im Hintergrund
    //Snippet: prop
    public string Lieblingsnahrung { get; set; }

    //Property, welche einen komplexen Datentypen abbildet
    public DateTime Geburtsdatum { get; set; }
    //Read-only Property mit Rückbezug auf andere Property
    public int AlterInJahren
    {
        get { return ((DateTime.Now - this.Geburtsdatum).Days / 365); }
    }
    #endregion

    #region Konstruktor
    //KONSTRUKTOREN sind spezielle Methoden, welche ein neues Objekt instanziiert und den Anfangszustand festlegt. Sie definieren sich
    ///durch den Namen (derselbe, wie die Klasse) und den nicht vorhandenen Rückgabetyp (nicht mal void)
    public Lebewesen(string name, string lieblingsnahrung, DateTime geburtsdatum)
    {
        this.Name = name;
        this.Lieblingsnahrung = lieblingsnahrung;
        this.Geburtsdatum = geburtsdatum;
    }

    //Es können mehrere Konstruktoren definiert werden, welche unterschiedliche Übergabeparameter haben (Überladung). Ein Konstruktor, der keine
    //Übergabeparameter hat, wird als Basiskonstruktor bezeichnet
    public Lebewesen()
    {

    }


    #endregion

    #region Methoden

    //MEMBERMETHODEN sind Funktionen, welche jedes Objekt einer Klasse besitzt und speziell mit diesem Objekt interagiert
    public Lebewesen GebäreKind(string kindname)
    {
        return new Lebewesen(kindname, this.Lieblingsnahrung, DateTime.Now);
    }

    #endregion

}

//Arbeitnehmer erbt mittels des :-Zeichens von der Person-Klasse und übernimmt somit alle Eigenschaften und Methoden von dieser.
class Mensch : Lebewesen
{
    //Zusätzliche Arbeitnehmer-eigene Eigenschaften
    public string Vorname { get; set; }
    public Mensch Mutter { get; set; }

    //Arbeitnehmer-Konstruktor, welcher per BASE-Stichwort den Konstruktor der Personklasse aufruft. Dieser erstellt dann eine Person, gibt diese
    ///an diesen Konstruktor zurück, welcher dann die zusätzlichen Eigenschaften einfügt
    public Mensch(string vorname, string nachname, string lieblingsnahrung, DateTime geburtsdatum, Mensch mutter = null) : base(nachname, lieblingsnahrung, geburtsdatum)
    {
        this.Vorname = vorname;
        this.Mutter = mutter;
    }

    //Mittels OVERRIDE können Methoden der Mutterklassen, welche mit VIRTUAL markiert sind, überschrieben werden. Bei Aufruf wird die neue Methode ausgeführt.
    //Mittels BASE kann ein Rückbezug zur nächst-höheren Klasse hergestellt werden.
    //Mit SEALED kann eine Überschreibung durch Kindklassen verindert werden.
    public sealed override string ToString()
    {
        string ausgabe = $"Der Mensch {this.Vorname} " + base.ToString();
        if (this.Mutter != null)
            ausgabe = ausgabe + $" Die Mutter ist {this.Mutter.Vorname}.";
        return ausgabe;
    }
}

public abstract class Fahrzeug // : object
{
    public int Geschwindigkeit { get; set; }

    public virtual void Fahren()
    {
        Console.WriteLine(ToString() + " fährt jetzt");
    }

    public abstract void Parken();

    public static Fahrzeug GeneriereFahrzeug()
    {
        Fahrzeug result;
        int i = new Random().Next(1, 2);
        switch (i)
        {
            case 1:     // Auto
                result = new Auto();
                break;
            default:    // bmw
                result = new BMW();
                break;
        }
        return result;
    }
}

public class Auto : Fahrzeug
{
    public override void Fahren()
    {
        base.Fahren();
        Console.WriteLine("Und zwar im Straßenverkehr");
    }

    public override void Parken()
    {
        throw new NotImplementedException();
    }
}

public class BMW: Auto
{
    /// <summary>
    /// ToString des BMWs
    /// </summary>
    /// <returns>naja, BMW</returns>
    public override string ToString()
    {
        return "Ein BMW als " + base.ToString()!;
    }
}

// So funktioniert DateTime.Now prinzipiell
//public class MyDateTime
//{
//    public static MyDateTime Now
//    {
//        get
//        {
//            return new MyDateTime(GetTime())
//        }
//    }
//}

class Program
{
    static void Main(string[] args)
    {
        Auto[] cars = new Auto[10];
        for (int i = 0; i < 10; i++)
        {
            Auto auto = new Auto();
            cars[i] = auto;
            auto.Fahren();
        }

        BMW bmw = new BMW();

        Console.WriteLine(bmw.ToString());
        Console.WriteLine(cars[0].ToString());

        Console.WriteLine("\n\n----------------------\n");
        var o = new object();

        object[] things = ["Hello", bmw, cars[0], o, 1, false, DayOfWeek.Friday, (int) DayOfWeek.Friday];
        foreach (var obj in things)
        {
            Console.WriteLine(obj);
        }


        GC.Collect();

        //Fahrzeug boot = new Fahrzeug(); // Geht nicht, weil Fahrzeug abstrakt
        //boot.Fahren();


        #region Modul 06-07
        //Demo M08 basiert auf Demo M07
        #endregion

        #region Modul 08: Vererbung

        //Instanziierung eines Objekts der vererbenden Klasse
        Lebewesen lebewesen = new Lebewesen("Bello", "Fleisch", new DateTime(2007, 4, 3));
        //Instanziierung eines Objekts der abgeleiteten Klasse
        Mensch mensch = new Mensch("Anna", "Meier", "Lasagne", new DateTime(1984, 5, 6));
        Mensch mensch2 = new Mensch("Maria", "Meier", "Schnitzel", new DateTime(1997, 5, 6), mensch);
        //Aufruf von Properties und Methoden, welche aus der Mutterklasse stammen
        Console.WriteLine(mensch2.AlterInJahren);
        Console.WriteLine(mensch2.Name);

        //Ausgabe der (überschriebenen) ToString()-Methoden
        Console.WriteLine(lebewesen);
        Console.WriteLine(mensch);
        Console.WriteLine(mensch2);

        //Aufruf einer Property der abgeleiteten Klasse
        Console.WriteLine(mensch2.Vorname);

        //Aufruf einer Property eines abhängigen Objekts
        Console.WriteLine(mensch2.Mutter.AlterInJahren);

        #endregion
    }
}

/*
 * Stack                                                                Heap
 *                                                                      |       |
 *                                                                      |       |
 *                                                                      |       |
 *                                                                      |       |
 *  Fahrzeug x|                                                         |       |
 *            |                                                      => |       |
 * 
 * 
 * int y |
 *       |
 * 
 * 
 * 
 * 
 * 
 * 
 */





