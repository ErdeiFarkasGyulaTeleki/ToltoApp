using ToltoApp;

List<Toltoallomas> toltok = [];

try
{
    foreach (string line in File.ReadAllLines("toltok.txt").Skip(1))
    {
        string[] adatok = line.Split('|');

        toltok.Add(new Toltoallomas(adatok[0], adatok[1], adatok[2], int.Parse(adatok[3]), int.Parse(adatok[4]), int.Parse(adatok[5]), bool.Parse(adatok[6])));
    }
}
catch (Exception exc)
{
    Console.WriteLine(exc);
}

Console.WriteLine($"Beolvasott töltőállomások száma: {toltok.Count} db");

Console.WriteLine("\n1. Szűrés és egyedi értékek:");
Console.WriteLine($"Üzemelő, legalább 150 kW-os töltők: {toltok.Where(t => t.TeljesitmenyKW > 150).Count()} db");
string tipusok = string.Join(", ", toltok.Select(t => t.Tipus).Distinct());
Console.WriteLine($"Előforduló töltőtípusok: {tipusok}");

Console.WriteLine("\n2. Top 3 legtöbbet használt töltőállomás:");
foreach (var t in toltok.OrderByDescending(t => t.NapiToltesDb).Take(3)) Console.WriteLine(t);

Console.WriteLine("\n3. Aggregációs statisztikák:");
Console.WriteLine($"Összes napi töltés a hálózatban: {toltok.Sum(t => t.NapiToltesDb)} db");
Console.WriteLine($"Átlagos töltési ár: {Math.Round(toltok.Average(t => t.ArFtKWh), 1)} Ft/kWh");
Console.WriteLine($"Legnagyobb teljesítmény: {toltok.Max(t => t.TeljesitmenyKW)} kW");
Console.WriteLine($"Legkisebb teljesítmény: {toltok.Min(t => t.TeljesitmenyKW)} kW");

Console.WriteLine("\n4. Elemkeresés és szélsőértékek:");
var legdragabbTolto = toltok.MaxBy(t => t.ArFtKWh);
if (legdragabbTolto != null)
{
    Console.WriteLine($"Legdrágább töltő: {legdragabbTolto.Azonosito} - {legdragabbTolto.Varos} ({legdragabbTolto.ArFtKWh} Ft/kWh)");
}

var legkevesebbNapi = toltok.MinBy(t => t.NapiToltesDb);
if (legkevesebbNapi != null)
{
    Console.WriteLine($"Legkevesebb napi töltés: {legkevesebbNapi.Azonosito} - {legkevesebbNapi.Varos} ({legkevesebbNapi.NapiToltesDb} db)");
}

var keresettAzonositos = toltok.First(t => t.Azonosito == "CH-107");
if (keresettAzonositos != null)
{
    Console.WriteLine($"CH-107 azonosítójú töltő: {keresettAzonositos.Varos} ({keresettAzonositos.Tipus}, {keresettAzonositos.TeljesitmenyKW} kW)");
}

var nemUzemlo = toltok.First(t => t.Tipus == "HPC" && t.Uzemel == false);
if (nemUzemlo != null)
{
    Console.WriteLine($"Első nem üzemelő HPC töltő: {nemUzemlo.Azonosito} ({nemUzemlo.Varos})");
}

Console.WriteLine("\n5. Logikai vizsgálatok:");
string haromszazotvenFeletti = toltok.Exists(t => t.TeljesitmenyKW >= 350) ? "Igen" : "Nem";
Console.WriteLine($"Van 350 kW-os töltőállomás: {haromszazotvenFeletti}");
string mindenToltoNagyobb = toltok.All(t => t.ArFtKWh > 150) ? "Igen" : "Nem";
Console.WriteLine($"Minden töltő ára 150 Ft/kWh feletti: {mindenToltoNagyobb}");
string szerepelSzolnok = toltok.Select(t => t.Varos).Contains("Szolnok") ? "Szerepel" : "Nem szerepel";
Console.WriteLine($"Szerepel Szolnok a városok között: {szerepelSzolnok}");

Console.WriteLine("\n6. Városonkénti összesítés:");
var varosok = toltok.Select(t => t.Varos).Distinct();
foreach (var varos in varosok)
{
    var varosInfo = toltok.Where(t => t.Varos ==  varos);
    Console.WriteLine($"- {varos}: {varosInfo.Count()} db állomás | Összes napi töltés: {varosInfo.Sum(v => v.NapiToltesDb)} db");
}

try
{
    var formazott = toltok
        .Where(t => t.Uzemel)
        .OrderBy(t => t.Azonosito)
        .Select(t => $"{t.Azonosito};{t.Varos};{t.Tipus};{t.TeljesitmenyKW};{t.ArFtKWh}");

    File.WriteAllLines("uzemelo_toltok.txt", formazott);

    Console.WriteLine("\nAz uzemelo_toltok.txt fájl sikeresen elkészült.");
}
catch (Exception exc)
{
    Console.WriteLine(exc);
}