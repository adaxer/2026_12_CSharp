namespace Modul13;

internal class Program
{
    static void Main(string[] args)
    {
        List<int> values = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        int[] vArray = new int[9] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        var evens = values
            .Where(isEven)
            .OrderBy(v=>v)
            .ToList();

        var evensSql = from value in values
                       where value % 2 == 0
                       orderby value
                       select value;

        var evens2 = vArray.Where(v => isEven(v)).ToList();

        evens = IEnumerableFunctions.WhereT(values, v => v % 2 == 0).ToList();
        evens = IEnumerableFunctions.OrderT(values, v => v).ToList();

        evens = values
            .WhereT(v => v % 2 == 0)
            .OrderT(v => v)
            .ToList();
    }

    public static bool isEven(int v)
    {
        return v % 2 == 0;
    }

    // Kann man auch so schreiben:
    // public static bool isEven(int v) => v % 2 == 0;

}

public static class IEnumerableFunctions
{
    public static IEnumerable<T> WhereT<T>(this IEnumerable<T> input, Func<T,bool> filter)
    {
        List<T> result = new List<T>();
        foreach (var item in input)
        {
            if(filter(item)==true)
            {
                result.Add(item);
            }
        }
        return result;
    }

    public static IEnumerable<T> OrderT<T>(this IEnumerable<T> values, Func<T, int> value)
    {
        // Hier eigentlich Sortierlogik
        return values.ToList();
    }
}


