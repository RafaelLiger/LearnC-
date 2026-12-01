namespace Exercicio3;
class Program
{
    static List<Sales> sales = new List<Sales>
    {
        new Sales(10, "Rafael", 150m, new DateTime(2026, 11, 30)),
        new Sales(2, "João", 80m, new DateTime(2026, 11, 29)),
        new Sales(6, "Maria", 250m, new DateTime(2026, 11, 28)),
        new Sales(10, "Rafael", 300m, new DateTime(2026, 11, 27)),
        new Sales(2, "João", 120m, new DateTime(2026, 11, 26)),
        new Sales(6, "Maria", 90m, new DateTime(2026, 11, 25)),
        new Sales(10, "Rafael", 50m, new DateTime(2026, 11, 24)),
        new Sales(2, "João", 400m, new DateTime(2026, 11, 23)),
        new Sales(6, "Maria", 180m, new DateTime(2026, 11, 22)),
        new Sales(10, "Rafael", 200m, new DateTime(2026, 11, 21))
    };
    static void Report()
    {
        Console.WriteLine("#====[ Sales above 100 ]======#");
        Console.WriteLine("|ID\t|Client\t|Sales\t|Date");

        var salesAbove100 = sales.Where(sale => sale.Value > 100);
        foreach(var sale in salesAbove100)
        {
            Console.WriteLine($"|{sale.Id}\t|{sale.Name}\t|${sale.Value}\t|{sale.Date}");
        }

        Console.WriteLine();
        Console.WriteLine("#====[ Total per group ]======#");

        var salesByClient = sales.GroupBy(sales => sales.Name);
        foreach(var group in salesByClient)
        {
            decimal total = group.Sum(sales => sales.Value);
            Console.WriteLine($"|{group.Key}: ${total}");
        }

        Console.WriteLine();

        var maxSale = sales.Max(sale => sale.Value);
        var minSale = sales.Min(sale => sale.Value);
        Console.WriteLine($"Maximum sale: {maxSale}\nMinimum sale: {minSale}");
    }
    static void Main(string[] args)
    {
       Report();

    }
}
