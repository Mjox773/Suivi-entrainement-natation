using System.Text.Json.Serialization;

namespace SuiviNatation.Models;

[JsonConverter(typeof(JsonStringEnumConverter<Nage>))]
public enum Nage
{
    Crawl,
    Brasse,
    Dos,
    Papillon,

    [JsonStringEnumMemberName("4 nages")]
    QuatreNages,
}

public static class NageExtensions
{
    /// <summary>Nom de la nage tel qu'affiché à l'utilisateur.</summary>
    public static string Libelle(this Nage nage) => nage switch
    {
        Nage.QuatreNages => "4 nages",
        _ => nage.ToString(),
    };
}
