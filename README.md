# Suivi d'entraînement natation

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Spectre.Console](https://img.shields.io/badge/UI-Spectre.Console-00BFFF)

Application console en C# pour enregistrer ses temps de natation et retrouver ses meilleures
performances. L'interface utilise [Spectre.Console](https://spectreconsole.net/) pour les menus
et les tableaux.

## Fonctionnalités

- **Ajouter une séance** : choix de la nage (crawl, brasse, dos, papillon, 4 nages), distance et temps.
- **Afficher l'historique** de toutes les séances dans un tableau.
- **Meilleurs temps** : le record pour chaque épreuve (nage + distance).
- Sauvegarde automatique des séances dans un fichier JSON.

## Prérequis

- [SDK .NET 10](https://dotnet.microsoft.com/download)

## Installation et lancement

```bash
git clone https://github.com/Mjox773/Suivi-entrainement-natation.git
cd Suivi-entrainement-natation
dotnet run
```

Le temps se saisit au format `mm:ss` (par exemple `01:05`).

## Structure du projet

| Fichier | Rôle |
|---|---|
| `Program.cs` | Menu principal et écrans (ajout, historique, records) |
| `Seance.cs` | Modèle d'une séance : date, nage, distance, temps |
| `seances.json` | Données enregistrées |
| `Suivi-entrainement-natation.csproj` | Configuration du projet et dépendances |

## Technologies

- C# / .NET 10
- [Spectre.Console](https://github.com/spectreconsole/spectre.console) pour l'interface en console
- `System.Text.Json` pour la sauvegarde des données
