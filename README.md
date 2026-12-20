# Suivi d'entraînement natation

[![CI](https://github.com/Mjox773/Suivi-entrainement-natation/actions/workflows/ci.yml/badge.svg)](https://github.com/Mjox773/Suivi-entrainement-natation/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)

Application console en C# pour enregistrer ses temps de natation, retrouver ses meilleures
performances et suivre son volume d'entraînement. L'interface utilise
[Spectre.Console](https://spectreconsole.net/) (menus, tableaux, graphiques).

## Fonctionnalités

- **Ajout d'une séance** : nage, distance, chrono au format natation (`1:02.45`, `28.73`) et date.
- **Historique** trié du plus récent au plus ancien, avec l'allure moyenne aux 100 m.
- **Meilleurs temps** par épreuve (nage + distance), avec la date du record.
- **Statistiques** : nombre de séances, distance totale, graphique de la distance par nage.
- **Suppression** d'une séance, avec confirmation.
- Saisies vérifiées : un chrono ou une date mal tapés sont redemandés au lieu de faire planter l'application.

## Prérequis

- [SDK .NET 10](https://dotnet.microsoft.com/download)

## Installation et lancement

```bash
git clone https://github.com/Mjox773/Suivi-entrainement-natation.git
cd Suivi-entrainement-natation
dotnet run --project src/SuiviNatation
```

Sous Visual Studio, ouvrir `SuiviNatation.slnx`.

## Tests

```bash
dotnet test
```

Les tests (xUnit) couvrent la lecture/l'affichage des chronos, le calcul des records et des
statistiques, ainsi que l'enregistrement des données. Ils sont lancés automatiquement par
GitHub Actions à chaque push et à chaque pull request.

## Données

Les séances sont enregistrées en JSON dans le dossier de données de l'utilisateur :

| Système | Emplacement |
|---|---|
| Windows | `%APPDATA%\SuiviNatation\seances.json` |
| Linux / macOS | `~/.config/SuiviNatation/seances.json` |

Le fichier est écrit via un fichier temporaire, ce qui évite de le corrompre si l'application
est interrompue pendant l'enregistrement.

## Structure du projet

```
├── src/SuiviNatation/
│   ├── Models/        Seance, Nage
│   ├── Services/      Chrono (format des temps), Statistiques, SeanceRepository (JSON)
│   ├── UI/            ApplicationConsole (menus et écrans Spectre.Console)
│   └── Program.cs     Point d'entrée
├── tests/SuiviNatation.Tests/
└── .github/workflows/ci.yml
```

## Pistes d'évolution

- Séances composées de plusieurs séries (échauffement, corps de séance, retour au calme)
- Distinction bassin de 25 m / 50 m
- Export CSV
- Courbe de progression sur une épreuve
