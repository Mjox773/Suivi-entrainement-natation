using System.Text.Json;
using SuiviNatation.Models;
using SuiviNatation.Services;

namespace SuiviNatation.Tests;

public sealed class SeanceRepositoryTests : IDisposable
{
    private readonly string _dossier = Path.Combine(Path.GetTempPath(), "SuiviNatationTests", Guid.NewGuid().ToString());

    private string Fichier => Path.Combine(_dossier, "seances.json");

    public void Dispose()
    {
        if (Directory.Exists(_dossier))
        {
            Directory.Delete(_dossier, recursive: true);
        }
    }

    [Fact]
    public void Charger_sans_fichier_renvoie_une_liste_vide()
    {
        Assert.Empty(new SeanceRepository(Fichier).Charger());
    }

    [Fact]
    public void Enregistrer_puis_Charger_conserve_les_seances()
    {
        var depot = new SeanceRepository(Fichier);
        var seance = new Seance
        {
            Date = new DateTime(2026, 12, 20),
            Nage = Nage.QuatreNages,
            Distance = 200,
            Temps = new TimeSpan(0, 0, 2, 31, 450),
        };

        depot.Enregistrer([seance]);
        Seance relue = Assert.Single(depot.Charger());

        Assert.Equal(seance.Date, relue.Date);
        Assert.Equal(seance.Nage, relue.Nage);
        Assert.Equal(seance.Distance, relue.Distance);
        Assert.Equal(seance.Temps, relue.Temps);
        Assert.Contains("\"4 nages\"", File.ReadAllText(Fichier));
    }

    [Fact]
    public void Charger_lit_le_format_de_la_premiere_version()
    {
        Directory.CreateDirectory(_dossier);
        File.WriteAllText(Fichier,
            """[{"Date":"2026-12-20T00:00:00+01:00","Nage":"Crawl","Distance":100,"Temps":"00:00:58"}]""");

        Seance seance = Assert.Single(new SeanceRepository(Fichier).Charger());

        Assert.Equal(Nage.Crawl, seance.Nage);
        Assert.Equal(TimeSpan.FromSeconds(58), seance.Temps);
    }

    [Fact]
    public void Charger_un_fichier_corrompu_leve_une_JsonException()
    {
        Directory.CreateDirectory(_dossier);
        File.WriteAllText(Fichier, "{ pas du json");

        Assert.ThrowsAny<JsonException>(() => new SeanceRepository(Fichier).Charger());
    }
}
