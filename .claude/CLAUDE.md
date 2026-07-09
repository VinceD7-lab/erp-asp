# Analyse Manager — ASP.NET Core 9 / EF Core / SQLite

## Vue d'ensemble

**Analyse Manager** (`erp-asp`) est une application de gestion de laboratoire multi-filières en français :
- **Filières** : Lait, Boissons, Agronomie, Santé Animale
- **Stack** : ASP.NET Core 9.0, Entity Framework Core 9.0.6, SQLite, Razor Views
- **Architecture** : MVC classique, controllers scaffoldés, pas d'API/Blazor/tests

## Structure clé

```
Controllers/      10 contrôleurs CRUD (un par entité sauf Resultats x4)
Models/           9 entités métier (Echantillon, Laiterie, Eleveur, Client, etc.)
Data/             AppDbContext (EF Core + HasData seed) + DbInitializer (runtime seed)
Views/            Razor templates (Shared/_Layout.cshtml + vues CRUD par contrôleur)
Migrations/       2 migrations EF Core (InitialCreate + ExtensionMultiFilieres)
Properties/       launchSettings.json (https 7118 / http 5087)
wwwroot/          CSS site (Bootstrap 5.3.3 + Bootstrap Icons 1.11.3 via CDN)
lait.db           SQLite (114 Ko) + fichiers WAL (lait.db-shm, lait.db-wal)
```

## Points critiques

### Sécurité
- **Aucune authentification** : pas de `[Authorize]`, pas de `AddAuthentication`
- Données métier (clients, résultats santé animale) **entièrement publiques**
- `Program.cs` configure `UseHttpsRedirection` et `UseHsts` en production ✓

### Développement
- **Pas de tests unitaires** — seul `dotnet build` comme vérification
- **Pas de git CI/CD** — git est local, pas de GitHub Actions
- Dépendances NuGet : EF Core 9.0.6 (Sqlite, Design, Tools) seulement
- `.gitignore` exclut `bin/`, `obj/`, `lait.db*`, `.vs/`, `secrets.json`

### Encodage/internationalisation
- **Texte métier en français** dans le code (labels, valeurs énumérées, seeds)
- Valeurs internes non accentuées (ex: `"Sante Animale"`) mais affichage avec accent (UI)
- Messages de validation côté serveur uniquement (pas de jQuery Unobtrusive Validation en client)
- CDN Bootstrap sans Subresource Integrity (SRI) → risque si CDN compromis

## Tâches communes

### Lancer l'application
```bash
dotnet run --urls "http://localhost:5099"
```
Tableau de bord sur http://localhost:5099, requête DB au démarrage pour seed.

### Compiler
```bash
dotnet build
```
Build rapide (~10s après premier `restore`). Résultat : `bin/Debug/net9.0/erp-asp.dll`.

### Ajouter une migration EF Core
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```
Attention : les données non-Lait sont injectées via `DbInitializer.SeedAsync` au runtime, pas via migrations.

### Déboguer
- Set `launchSettings.json` profile à `Development` pour logs détaillés
- Vérifier `appsettings.Development.json` (logging level)
- Exceptions affichées via `/Home/Error` si présentes

## Problèmes connus

| Catégorie | Détail |
|---|---|
| **Architecture** | 4 contrôleurs `ResultatsXxx` quasi-identiques — refactor générique possible |
| **Sécurité** | Aucun contrôle d'accès, données librement accessibles |
| **Tests** | Absence totale de couverture unitaire |
| **Frontend** | CDN Bootstrap sans SRI, pas de validation client |
| **Modèles** | Pas de `[EmailAddress]`, `[Phone]` sur les champs email/téléphone |

## Notes pour Claude Code

- **Encodage** : toujours vérifier les accents français après édits massifs (moijbake historique via PowerShell)
- **Git** : dépôt initialisé le 2026-07-09 (commit `cf31c7b`), branche `main`
- **Build** : ajouter `<SatelliteResourceLanguages>fr</SatelliteResourceLanguages>` au `.csproj` pour réduire la taille des artefacts (exclut les satellites non-français de Roslyn/EF Design)
- **Pas de hook** : le projet ne définit aucun hook personnalisé Claude Code (`.claude/settings.json`)
