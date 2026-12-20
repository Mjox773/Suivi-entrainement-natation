using System.Text.Json;
using Spectre.Console;

string fichier = "seances.json";
List<Seance> seances = new List<Seance>();
if (File.Exists(fichier))
{
    seances = JsonSerializer.Deserialize<List<Seance>>(File.ReadAllText(fichier)) ?? new List<Seance>();
}

bool continuer = true;
AnsiConsole.Write(new FigletText("Natation").Color(Color.Aqua));

while (continuer)
{
    string choix = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[yellow]Que veux-tu faire ?[/]")
            .AddChoices("Ajouter une séance", "Afficher l'historique", "Meilleurs temps", "Quitter"));

    switch (choix)
    {
        case "Ajouter une séance": Ajouter(); break;
        case "Afficher l'historique": Afficher(); break;
        case "Meilleurs temps": Records(); break;
        case "Quitter": continuer = false; break;
    }
}

void Ajouter()
{
    string nage = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Nage :")
            .AddChoices("Crawl", "Brasse", "Dos", "Papillon", "4 nages"));
    int distance = AnsiConsole.Ask<int>("Distance (m) :");

    string texteTemps = AnsiConsole.Ask<string>("Temps (mm:ss ou h:mm:ss) :");
    if (texteTemps.Split(':').Length == 2)
    {
        texteTemps = "00:" + texteTemps;
    }
    TimeSpan temps = TimeSpan.Parse(texteTemps);

    seances.Add(new Seance { Date = DateTime.Today, Nage = nage, Distance = distance, Temps = temps });
    File.WriteAllText(fichier, JsonSerializer.Serialize(seances));
    AnsiConsole.MarkupLine("[green]Séance ajoutée ![/]");
}

void Afficher()
{
    Table table = new Table().Border(TableBorder.Rounded);
    table.AddColumn("Date");
    table.AddColumn("Nage");
    table.AddColumn("Distance");
    table.AddColumn("Temps");

    foreach (Seance s in seances)
    {
        table.AddRow(s.Date.ToString("dd/MM/yyyy"), s.Nage, $"{s.Distance} m", FormatTemps(s.Temps));
    }
    AnsiConsole.Write(table);
}

void Records()
{
    Dictionary<string, TimeSpan> meilleurs = new Dictionary<string, TimeSpan>();
    foreach (Seance s in seances)
    {
        string cle = $"{s.Nage} {s.Distance} m";
        if (!meilleurs.ContainsKey(cle) || s.Temps < meilleurs[cle])
        {
            meilleurs[cle] = s.Temps;
        }
    }

    Table table = new Table().Border(TableBorder.Rounded);
    table.AddColumn("Épreuve");
    table.AddColumn("[gold1]Record[/]");
    foreach (var paire in meilleurs)
    {
        table.AddRow(paire.Key, FormatTemps(paire.Value));
    }
    AnsiConsole.Write(table);
}

string FormatTemps(TimeSpan t)
{
    if (t.Hours > 0)
    {
        return t.ToString(@"h\:mm\:ss");
    }
    return t.ToString(@"mm\:ss");
}