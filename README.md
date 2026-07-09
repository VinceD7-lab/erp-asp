# Analyse Manager — Tableau de bord multi-filières

Application web ASP.NET Core MVC de gestion des analyses de laboratoire pour 4 filières métier : **Lait**, **Boissons**, **Agronomie** et **Santé Animale**.

## Stack technique

| Composant | Version |
|---|---|
| ASP.NET Core MVC + Razor Views | 9.0 |
| Entity Framework Core + SQLite | 9.0.6 |
| Bootstrap | 5.3 |
| Bootstrap Icons | 1.11.3 |

## Modèle conceptuel

```
Laiterie ──< Eleveur ─────────────┐
                                  ▼
                            Echantillon  ──── ResultatAnalyse      (Lait)
Client (Artisan/Agriculteur/Vétérinaire) ──── ResultatBoisson      (Boissons)
                                        ──── ResultatAgronomie    (Agronomie)
                                        ──── ResultatSanteAnimale (Santé Animale)
                                  ▲
TourneeRamassage ─────────────────┘
```

- `Echantillon.Filiere` détermine la filière (`Lait`, `Boisson`, `Agronomie`, `Sante Animale`)
- Les FK `IdEleveur` / `IdTournee` sont utilisées uniquement pour la filière Lait (nullable sinon)
- La FK `IdClient` est utilisée pour les 3 autres filières

## Entités

### Filière Lait

| Entité | Description |
|---|---|
| `Laiterie` | Acheteur industriel (code agréage, contact) |
| `Eleveur` | Producteur rattaché à une laiterie (n° cheptel, quota) |
| `TourneeRamassage` | Collecte logistique (chauffeur, camion, date, température) |
| `Echantillon` | Prélèvement anonymisé par code-barres, commun à toutes les filières |
| `ResultatAnalyse` | TB, TP, cellules somatiques, germes totaux, inhibiteurs, point de congélation |

### Filières Boissons / Agronomie / Santé Animale

| Entité | Description |
|---|---|
| `Client` | Donneur d'ordre générique (Artisan cidricole, Agriculteur, Vétérinaire…) |
| `ResultatBoisson` | Degré alcool, sucres résiduels, acidité totale, CO2, conformité étiquetage |
| `ResultatAgronomie` | pH sol, matière organique, N/P2O5/K2O, valeur UCL fourrage |
| `ResultatSanteAnimale` | Espèce cible, pathogène recherché, méthode (PCR/ELISA), index sérologique, interprétation |

## Prérequis

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9)

## Lancer l'application

```powershell
cd erp-asp
dotnet run
```

Ouvrir le navigateur sur **http://localhost:5087**.

La base de données SQLite (`lait.db`) est créée et alimentée automatiquement au premier démarrage.

## Données de démonstration

Au démarrage, l'application insère automatiquement :

- **Filière Lait** : 3 laiteries, 5 éleveurs, 3 tournées, 5 échantillons, 3 résultats d'analyses
- **Autres filières** : 3 clients (1 artisan, 1 agriculteur, 1 vétérinaire), 6 échantillons (2 par filière), 3 résultats

## Structure du projet

```
erp-asp/
├── Controllers/
│   ├── HomeController.cs              # Dashboard KPIs multi-filières
│   ├── LaiteriesController.cs         # CRUD Laiteries
│   ├── EleveursController.cs          # CRUD Éleveurs
│   ├── TourneesRamassageController.cs # CRUD Tournées
│   ├── EchantillonsController.cs      # CRUD Échantillons (filtrage par filière)
│   ├── ResultatsAnalysesController.cs # CRUD Résultats Lait
│   ├── ClientsController.cs           # CRUD Clients (Boissons/Agro/Santé)
│   ├── ResultatsBoissonsController.cs # CRUD Résultats Boissons
│   ├── ResultatsAgronomieController.cs# CRUD Résultats Agronomie
│   └── ResultatsSanteAnimaleController.cs # CRUD Résultats Santé Animale
├── Data/
│   ├── AppDbContext.cs                # Contexte EF Core + seed Lait (HasData)
│   └── DbInitializer.cs              # Seed runtime pour filières non-Lait
├── Models/
│   ├── Laiterie.cs / Eleveur.cs / TourneeRamassage.cs
│   ├── Echantillon.cs                 # Entité centrale multi-filière
│   ├── Client.cs                      # Client générique hors Lait
│   ├── ResultatAnalyse.cs             # Résultats Lait
│   ├── ResultatBoisson.cs             # Résultats Boissons
│   ├── ResultatAgronomie.cs           # Résultats Agronomie
│   └── ResultatSanteAnimale.cs        # Résultats Santé Animale
├── Migrations/
│   ├── 20260625101552_InitialCreate
│   └── 20260625135401_ExtensionMultiFilieres
├── Views/
│   ├── Home/Index.cshtml              # Dashboard 4 domaines avec KPI cards
│   ├── Shared/_Layout.cshtml          # Sidebar collapsible par domaine
│   ├── Laiteries/ Eleveurs/ TourneesRamassage/
│   ├── Echantillons/                  # Create.cshtml avec champs conditionnels JS
│   ├── ResultatsAnalyses/
│   ├── Clients/
│   ├── ResultatsBoissons/
│   ├── ResultatsAgronomie/
│   └── ResultatsSanteAnimale/
├── wwwroot/css/site.css               # Styles KPI cards et sidebar
├── lait.db                            # Base SQLite (générée au démarrage)
├── appsettings.json                   # ConnectionString SQLite
└── erp-asp.csproj                        # Packages EF Core 9.0.6
```

## Navigation (sidebar)

La sidebar est organisée en 4 domaines collapsibles :

| Domaine | Couleur | Sections |
|---|---|---|
| Lait | Bleu | Laiteries · Éleveurs · Tournées · Échantillons · Résultats |
| Boissons | Vert | Clients · Échantillons · Résultats |
| Agronomie | Jaune | Clients · Échantillons · Résultats |
| Santé Animale | Rouge | Clients · Échantillons · Résultats |

## Migrations EF Core

```powershell
# Installer l'outil (une seule fois)
dotnet tool install --global dotnet-ef --version 9.0.6

# Créer une nouvelle migration
dotnet-ef migrations add NomMigration

# Appliquer les migrations
dotnet-ef database update
```

> **Note SQLite** : lors d'une migration `AlterColumn` avec SQLite, EF Core reconstruit la table entière. Pour éviter les conflits de contraintes NOT NULL sur les seed data, les données des filières non-Lait sont insérées par `DbInitializer` au runtime (pas dans `HasData`).
