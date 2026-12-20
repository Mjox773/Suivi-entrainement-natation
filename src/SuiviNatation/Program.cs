using System.Text.Json;
using Spectre.Console;
using SuiviNatation.Models;
using SuiviNatation.Services;
using SuiviNatation.UI;

var depot = new SeanceRepository(SeanceRepository.CheminParDefaut());

List<Seance> seances;
try
{
    seances = depot.Charger();
}
catch (JsonException)
{
    AnsiConsole.MarkupLine($"[red]Le fichier de données est illisible :[/] {Markup.Escape(depot.Chemin)}");
    AnsiConsole.MarkupLine("Corrige-le ou déplace-le, puis relance l'application.");
    return 1;
}

new ApplicationConsole(seances, depot).Lancer();
return 0;
