using System.Globalization;
using System.Text.RegularExpressions;

namespace SuiviNatation.Services;

/// <summary>
/// Lecture et affichage des chronos au format natation : <c>m:ss.cc</c> ou <c>ss.cc</c>.
/// </summary>
public static partial class Chrono
{
    [GeneratedRegex(@"^(?:(?<min>\d{1,3}):)?(?<sec>\d{1,2})(?:[.,](?<cent>\d{1,2}))?$")]
    private static partial Regex FormatSaisie();

    /// <summary>
    /// Convertit une saisie (« 1:02.45 », « 28,73 », « 59 »…) en durée.
    /// Renvoie <c>false</c> si le format est invalide ou si le temps est nul.
    /// </summary>
    public static bool TryParse(string? saisie, out TimeSpan temps)
    {
        temps = TimeSpan.Zero;
        if (string.IsNullOrWhiteSpace(saisie))
        {
            return false;
        }

        Match correspondance = FormatSaisie().Match(saisie.Trim());
        if (!correspondance.Success)
        {
            return false;
        }

        bool avecMinutes = correspondance.Groups["min"].Success;
        int minutes = avecMinutes ? Lire(correspondance.Groups["min"].Value) : 0;
        int secondes = Lire(correspondance.Groups["sec"].Value);
        if (avecMinutes && secondes >= 60)
        {
            return false;
        }

        int centiemes = correspondance.Groups["cent"].Success
            ? Lire(correspondance.Groups["cent"].Value.PadRight(2, '0'))
            : 0;

        temps = TimeSpan.FromMinutes(minutes)
              + TimeSpan.FromSeconds(secondes)
              + TimeSpan.FromMilliseconds(centiemes * 10);
        return temps > TimeSpan.Zero;
    }

    /// <summary>Affiche une durée au format <c>m:ss.cc</c>, ou <c>ss.cc</c> sous la minute.</summary>
    public static string Formater(TimeSpan temps)
    {
        int minutes = (int)temps.TotalMinutes;
        int centiemes = temps.Milliseconds / 10;
        return minutes > 0
            ? $"{minutes}:{temps.Seconds:00}.{centiemes:00}"
            : $"{temps.Seconds}.{centiemes:00}";
    }

    private static int Lire(string nombre) => int.Parse(nombre, CultureInfo.InvariantCulture);
}
