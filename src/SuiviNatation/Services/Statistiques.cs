using SuiviNatation.Models;

namespace SuiviNatation.Services;

public static class Statistiques
{
    /// <summary>Meilleure performance pour chaque couple (nage, distance).</summary>
    public static IReadOnlyList<Seance> MeilleursTemps(IEnumerable<Seance> seances) =>
        seances
            .GroupBy(s => (s.Nage, s.Distance))
            .Select(groupe => groupe.MinBy(s => s.Temps)!)
            .OrderBy(s => s.Nage)
            .ThenBy(s => s.Distance)
            .ToList();

    public static int DistanceTotale(IEnumerable<Seance> seances) => seances.Sum(s => s.Distance);

    public static IReadOnlyDictionary<Nage, int> DistanceParNage(IEnumerable<Seance> seances) =>
        seances
            .GroupBy(s => s.Nage)
            .OrderBy(groupe => groupe.Key)
            .ToDictionary(groupe => groupe.Key, groupe => groupe.Sum(s => s.Distance));
}
