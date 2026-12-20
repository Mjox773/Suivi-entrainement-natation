using SuiviNatation.Models;
using SuiviNatation.Services;

namespace SuiviNatation.Tests;

public class StatistiquesTests
{
    private static Seance S(Nage nage, int distance, double secondes, int jour = 1) => new()
    {
        Date = new DateTime(2026, 12, jour),
        Nage = nage,
        Distance = distance,
        Temps = TimeSpan.FromSeconds(secondes),
    };

    [Fact]
    public void MeilleursTemps_garde_le_plus_rapide_par_epreuve()
    {
        Seance[] seances =
        [
            S(Nage.Crawl, 100, 60, jour: 1),
            S(Nage.Crawl, 100, 58, jour: 2),
            S(Nage.Crawl, 50, 27),
            S(Nage.Dos, 100, 70),
        ];

        IReadOnlyList<Seance> records = Statistiques.MeilleursTemps(seances);

        Assert.Equal(3, records.Count);
        Seance crawl100 = Assert.Single(records, r => r.Nage == Nage.Crawl && r.Distance == 100);
        Assert.Equal(TimeSpan.FromSeconds(58), crawl100.Temps);
        Assert.Equal(new DateTime(2026, 12, 2), crawl100.Date);
    }

    [Fact]
    public void MeilleursTemps_sans_seance_renvoie_une_liste_vide()
    {
        Assert.Empty(Statistiques.MeilleursTemps([]));
    }

    [Fact]
    public void Distances_sont_additionnees_au_total_et_par_nage()
    {
        Seance[] seances = [S(Nage.Crawl, 100, 60), S(Nage.Crawl, 200, 130), S(Nage.Brasse, 50, 40)];

        Assert.Equal(350, Statistiques.DistanceTotale(seances));

        IReadOnlyDictionary<Nage, int> parNage = Statistiques.DistanceParNage(seances);
        Assert.Equal(300, parNage[Nage.Crawl]);
        Assert.Equal(50, parNage[Nage.Brasse]);
        Assert.False(parNage.ContainsKey(Nage.Dos));
    }

    [Fact]
    public void AllureAu100_ramene_le_temps_a_100_metres()
    {
        Assert.Equal(TimeSpan.FromSeconds(65), S(Nage.Crawl, 200, 130).AllureAu100);
        Assert.Equal(TimeSpan.FromSeconds(80), S(Nage.Brasse, 50, 40).AllureAu100);
    }
}
