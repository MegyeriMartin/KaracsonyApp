
using KaracsonyApp;

List<ajandek> ajandekok = new List<ajandek>();

foreach (string sor in File.ReadAllLines("ajandekok.txt").Skip(1))
{
    string[] adatok = sor.Split('|');

    ajandek ajandek = new ajandek(
        adatok[0],
        adatok[1],
        adatok[2],
        adatok[3],
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
    );

    ajandekok.Add(ajandek);
}

Console.WriteLine($"Beolvasott ajándékok száma: {ajandekok.Count} db");

Console.WriteLine("1. Szűrés és egyedi értékek:");

int becsomagoltKicsi = ajandekok
    .Count(a => a.Becsomagolva && a.SulyGramm <= 1000);

Console.WriteLine($"Becsomagolt legfeljebb 1000 grammos ajándékok: {becsomagoltKicsi} db");

var kategoriak = ajandekok.Select(a => a.Kategoria).Distinct();

Console.WriteLine("Előforduló kategóriák: " + string.Join(", ", kategoriak));

Console.WriteLine("2. Top 3 legértékesebb karácsonyi ajándék:");

var top3 = ajandekok.OrderByDescending(a => a.GyartasiKoltsegEur).Take(3);

foreach (var a in top3)
{
    Console.WriteLine(a);
}

Console.WriteLine("3. Aggregációs statisztikák:");

int osszsuly = ajandekok.Sum(a => a.SulyGramm);
double atlagkoltseg = ajandekok.Average(a => a.GyartasiKoltsegEur);
int legnagyobbSuly = ajandekok.Max(a => a.SulyGramm);
int legkisebbSuly = ajandekok.Min(a => a.SulyGramm);

Console.WriteLine($"Ajándékok összsúlya: {osszsuly} g");
Console.WriteLine($"Átlagos gyártási költség: {atlagkoltseg:F1} EUR");
Console.WriteLine($"Legnagyobb súly: {legnagyobbSuly} g");
Console.WriteLine($"Legkisebb súly: {legkisebbSuly} g");

Console.WriteLine("4. Elemkeresés és szélsőértékek:");

var legdragabb = ajandekok
    .OrderByDescending(a => a.GyartasiKoltsegEur)
    .First();

Console.WriteLine($"Legdrágább ajándék: {legdragabb.Kod} - {legdragabb.AjandekNev} ({legdragabb.GyartasiKoltsegEur} EUR)");

var legkonnyebb = ajandekok.OrderBy(a => a.SulyGramm).First();

Console.WriteLine($"Legkönnyebb ajándék: {legkonnyebb.Kod} - {legkonnyebb.AjandekNev} ({legkonnyebb.SulyGramm} g)");

var keresett = ajandekok.FirstOrDefault(a => a.Kod == "AJ-105");

if (keresett != null)
{
    Console.WriteLine($"AJ-105 kódú ajándék: {keresett.AjandekNev} ({keresett.Kategoria} - {keresett.Muhely})");
}

var elsoElektronika = ajandekok.FirstOrDefault(a => a.Kategoria == "Elektronika" && !a.Becsomagolva);

if (elsoElektronika != null)
{
    Console.WriteLine($"Első becsomagolatlan elektronikai ajándék: {elsoElektronika.Kod} - {elsoElektronika.AjandekNev}");
}

Console.WriteLine("5. Logikai vizsgálatok:");

bool vanNehez = ajandekok.Any(a => a.SulyGramm > 2000);
bool mindenKoltsegJo = ajandekok.All(a => a.GyartasiKoltsegEur >= 10);

List<string> muhelyek = ajandekok.Select(a => a.Muhely).Distinct().ToList();

bool vanJegpalota = muhelyek.Contains("Jegpalota-muhely");

Console.WriteLine($"Van 2000 gramm feletti ajándék: {(vanNehez ? "Igen" : "Nem")}");
Console.WriteLine($"Minden ajándék költsége legalább 10 EUR: {(mindenKoltsegJo ? "Igen" : "Nem")}");
Console.WriteLine($"Szerepel a Jegpalota-muhely: {(vanJegpalota ? "Szerepel" : "Nem szerepel")}");

Console.WriteLine("6. Műhelyenkénti összesítés:");

var csoportok = ajandekok.GroupBy(a => a.Muhely);

foreach (var csoport in csoportok)
{
    int darab = csoport.Count();
    int koltseg = csoport.Sum(a => a.GyartasiKoltsegEur);

    Console.WriteLine($"- {csoport.Key}: {darab} db ajándék | Összköltség: {koltseg} EUR");
}

var szanraKesz = ajandekok.Where(a => a.Becsomagolva).OrderBy(a => a.AjandekNev).Select(a => $"{a.Kod};{a.AjandekNev};{a.Kategoria};{a.SulyGramm};{a.GyartasiKoltsegEur}");

File.WriteAllLines("szanra_kesz_ajandekok.txt", szanraKesz);

Console.WriteLine("A szanra_kesz_ajandekok.txt fájl sikeresen elkészült.");
