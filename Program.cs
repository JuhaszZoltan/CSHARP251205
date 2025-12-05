const string ForrasFile = "..\\..\\..\\res\\diszek.txt";

List<NapiMunka> forgalom = [];
using StreamReader sr = new(ForrasFile);
while (!sr.EndOfStream) forgalom.Add(new(sr.ReadLine()));

Console.WriteLine($"elkeszitett diszek szama: {NapiMunka.KeszultDb} db");

var f5 = forgalom.Any(m => m.NapiOsszKesz == 0);
Console.WriteLine($"{(f5 ? "VOLT" : "NEM VOLT")}" +
    $" olyan nap, amikor egyetlen disz sem keszult");

int f6 = -1;
while (f6 < 1 || f6 > 40)
{
    Console.Write("adja meg a keresett nap sorszamat: ");
    _ = int.TryParse(Console.ReadLine(), out f6);
}

int hk = forgalom
    .Where(n => n.Nap <= f6)
    .Sum(m => m.HarangKesz + m.HarangEladott);
int ak = forgalom
    .Where(n => n.Nap <= f6)
    .Sum(m => m.AngyalkaKesz + m.AngyalkaEladott);
int fk = forgalom
    .Where(n => n.Nap <= f6)
    .Sum(m => m.FenyofaKesz + m.FenyofaEladott);

Console.WriteLine($"{f6}. nap vegen: " +
    $"harang: {hk} db, " +
    $"anygyal: {ak} db, " +
    $"fa: {fk} db.");

Dictionary<string, int> f7dict = new() {
    { "Harang", forgalom.Sum(m => m.HarangEladott) * -1 },
    { "Angyalka", forgalom.Sum(m => m.AngyalkaEladott) * -1},
    { "Fenyőfa", forgalom.Sum(m => m.FenyofaEladott) * -1}};
var f7max = f7dict.Max(e => e.Value);
var f7 = f7dict.Where(e => e.Value == f7max).Select(e => e.Key);
Console.WriteLine($"legtobb erladott disz: {f7max} db");
Console.WriteLine($"ezekbol lett eladva ennyi: {string.Join(", ", f7)}");




