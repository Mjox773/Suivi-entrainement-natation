using System.Text.Json.Serialization;

namespace SuiviNatation.Models;

/// <summary>Un temps réalisé sur une distance et une nage données.</summary>
public sealed class Seance
{
    public DateTime Date { get; set; }

    public Nage Nage { get; set; }

    /// <summary>Distance nagée, en mètres.</summary>
    public int Distance { get; set; }

    public TimeSpan Temps { get; set; }

    /// <summary>Temps ramené à 100 m (allure moyenne).</summary>
    [JsonIgnore]
    public TimeSpan AllureAu100 =>
        Distance > 0 ? TimeSpan.FromTicks(Temps.Ticks * 100 / Distance) : TimeSpan.Zero;

    /// <summary>Libellé de l'épreuve, par exemple « 100 m Crawl ».</summary>
    [JsonIgnore]
    public string Epreuve => $"{Distance} m {Nage.Libelle()}";
}
