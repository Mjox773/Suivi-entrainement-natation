using System.Globalization;
using Spectre.Console;
using SuiviNatation.Models;
using SuiviNatation.Services;

namespace SuiviNatation.UI;

/// <summary>Menu principal et écrans de l'application console.</summary>
public sealed class ApplicationConsole(List<Seance> seances, SeanceRepository depot)
{
    private const string ChoixAjouter = "Ajouter une séance";
    private const string ChoixHistorique = "Afficher l'historique";
    private const string ChoixRecords = "Meilleurs temps";
    private const string ChoixStatistiques = "Statistiques";
    private const string ChoixSupprimer = "Supprimer une séance";
    private const string ChoixQuitter = "Quitter";

    private const string FormatDate = "dd/MM/yyyy";
    private static readonly CultureInfo Francais = CultureInfo.GetCultureInfo("fr-FR");

    public void Lancer()
    {
        AnsiConsole.Write(new FigletText("Natation").Color(Color.Aqua));

        while (true)
        {
            string choix = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Que veux-tu faire ?[/]")
                    .AddChoices(ChoixAjouter, ChoixHistorique, ChoixRecords,
                                ChoixStatistiques, ChoixSupprimer, ChoixQuitter));

            switch (choix)
            {
                case ChoixAjouter: AjouterSeance(); break;
                case ChoixHistorique: AfficherHistorique(); break;
                case ChoixRecords: AfficherRecords(); break;
                case ChoixStatistiques: AfficherStatistiques(); break;
                case ChoixSupprimer: SupprimerSeance(); break;
                case ChoixQuitter: return;
            }

            AnsiConsole.WriteLine();
        }
    }

    private void AjouterSeance()
    {
        Nage nage = AnsiConsole.Prompt(
            new SelectionPrompt<Nage>()
                .Title("Nage :")
                .UseConverter(n => n.Libelle())
                .AddChoices(Enum.GetValues<Nage>()));

        int distance = AnsiConsole.Prompt(
            new TextPrompt<int>("Distance (m) :")
                .Validate(d => d is > 0 and <= 10_000
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]La distance doit être comprise entre 1 et 10 000 m.[/]")));

        string saisieTemps = AnsiConsole.Prompt(
            new TextPrompt<string>("Temps [grey](m:ss.cc, ex. 1:02.45)[/] :")
                .Validate(t => Chrono.TryParse(t, out _)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Format attendu : m:ss.cc (ex. 1:02.45) ou ss.cc (ex. 28.73).[/]")));
        Chrono.TryParse(saisieTemps, out TimeSpan temps);

        DateTime date = DemanderDate();

        seances.Add(new Seance { Date = date, Nage = nage, Distance = distance, Temps = temps });
        depot.Enregistrer(seances);
        AnsiConsole.MarkupLine("[green]Séance ajoutée ![/]");
    }

    private static DateTime DemanderDate()
    {
        string saisie = AnsiConsole.Prompt(
            new TextPrompt<string>("Date [grey](jj/mm/aaaa)[/] :")
                .DefaultValue(DateTime.Today.ToString(FormatDate, Francais))
                .Validate(s => EssayerLireDate(s, out DateTime d) && d <= DateTime.Today
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]Date invalide ou dans le futur.[/]")));

        EssayerLireDate(saisie, out DateTime date);
        return date;
    }

    private static bool EssayerLireDate(string saisie, out DateTime date) =>
        DateTime.TryParseExact(saisie.Trim(), FormatDate, Francais, DateTimeStyles.None, out date);

    private void AfficherHistorique()
    {
        if (AucuneSeance())
        {
            return;
        }

        Table table = new Table().Border(TableBorder.Rounded)
            .AddColumn("Date")
            .AddColumn("Épreuve")
            .AddColumn(new TableColumn("Temps").RightAligned())
            .AddColumn(new TableColumn("Allure /100 m").RightAligned());

        foreach (Seance s in seances.OrderByDescending(s => s.Date))
        {
            table.AddRow(
                s.Date.ToString(FormatDate, Francais),
                Markup.Escape(s.Epreuve),
                Chrono.Formater(s.Temps),
                Chrono.Formater(s.AllureAu100));
        }

        AnsiConsole.Write(table);
    }

    private void AfficherRecords()
    {
        if (AucuneSeance())
        {
            return;
        }

        Table table = new Table().Border(TableBorder.Rounded)
            .AddColumn("Épreuve")
            .AddColumn(new TableColumn("[gold1]Record[/]").RightAligned())
            .AddColumn("Date");

        foreach (Seance record in Statistiques.MeilleursTemps(seances))
        {
            table.AddRow(
                Markup.Escape(record.Epreuve),
                $"[gold1]{Chrono.Formater(record.Temps)}[/]",
                record.Date.ToString(FormatDate, Francais));
        }

        AnsiConsole.Write(table);
    }

    private void AfficherStatistiques()
    {
        if (AucuneSeance())
        {
            return;
        }

        AnsiConsole.MarkupLine($"Séances enregistrées : [aqua]{seances.Count}[/]");
        AnsiConsole.MarkupLine($"Distance totale : [aqua]{Statistiques.DistanceTotale(seances):N0} m[/]");
        AnsiConsole.WriteLine();

        BarChart graphique = new BarChart()
            .Width(60)
            .Label("[aqua]Distance par nage (m)[/]");

        foreach ((Nage nage, int distance) in Statistiques.DistanceParNage(seances))
        {
            graphique.AddItem(nage.Libelle(), distance, Color.Aqua);
        }

        AnsiConsole.Write(graphique);
    }

    private void SupprimerSeance()
    {
        if (AucuneSeance())
        {
            return;
        }

        Seance aSupprimer = AnsiConsole.Prompt(
            new SelectionPrompt<Seance>()
                .Title("Quelle séance supprimer ?")
                .PageSize(10)
                .UseConverter(s => Markup.Escape(
                    $"{s.Date.ToString(FormatDate, Francais)} · {s.Epreuve} · {Chrono.Formater(s.Temps)}"))
                .AddChoices(seances.OrderByDescending(s => s.Date)));

        if (!AnsiConsole.Confirm("Confirmer la suppression ?", defaultValue: false))
        {
            AnsiConsole.MarkupLine("[grey]Suppression annulée.[/]");
            return;
        }

        seances.Remove(aSupprimer);
        depot.Enregistrer(seances);
        AnsiConsole.MarkupLine("[green]Séance supprimée.[/]");
    }

    private bool AucuneSeance()
    {
        if (seances.Count > 0)
        {
            return false;
        }

        AnsiConsole.MarkupLine("[grey]Aucune séance enregistrée pour l'instant.[/]");
        return true;
    }
}
