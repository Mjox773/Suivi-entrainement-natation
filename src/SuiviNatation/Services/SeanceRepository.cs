using System.Text.Json;
using SuiviNatation.Models;

namespace SuiviNatation.Services;

/// <summary>Enregistre et relit les séances dans un fichier JSON.</summary>
public sealed class SeanceRepository(string chemin)
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public string Chemin { get; } = chemin;

    /// <summary>Emplacement par défaut : dossier de données de l'utilisateur (AppData sous Windows).</summary>
    public static string CheminParDefaut() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SuiviNatation",
        "seances.json");

    /// <exception cref="JsonException">Le fichier existe mais son contenu est illisible.</exception>
    public List<Seance> Charger()
    {
        if (!File.Exists(Chemin))
        {
            return [];
        }

        string json = File.ReadAllText(Chemin);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<Seance>>(json, Options) ?? [];
    }

    /// <summary>
    /// Écrit d'abord dans un fichier temporaire puis le renomme :
    /// une coupure pendant l'écriture ne peut pas corrompre les données existantes.
    /// </summary>
    public void Enregistrer(IEnumerable<Seance> seances)
    {
        string? dossier = Path.GetDirectoryName(Chemin);
        if (!string.IsNullOrEmpty(dossier))
        {
            Directory.CreateDirectory(dossier);
        }

        string temporaire = Chemin + ".tmp";
        File.WriteAllText(temporaire, JsonSerializer.Serialize(seances, Options));
        File.Move(temporaire, Chemin, overwrite: true);
    }
}
