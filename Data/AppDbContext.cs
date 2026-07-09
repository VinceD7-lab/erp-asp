using ErpAsp.Models;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Laiterie> Laiteries => Set<Laiterie>();
    public DbSet<Eleveur> Eleveurs => Set<Eleveur>();
    public DbSet<TourneeRamassage> TourneesRamassage => Set<TourneeRamassage>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Echantillon> Echantillons => Set<Echantillon>();
    public DbSet<ResultatAnalyse> ResultatsAnalyses => Set<ResultatAnalyse>();
    public DbSet<ResultatBoisson> ResultatsBoissons => Set<ResultatBoisson>();
    public DbSet<ResultatAgronomie> ResultatsAgronomie => Set<ResultatAgronomie>();
    public DbSet<ResultatSanteAnimale> ResultatsSanteAnimale => Set<ResultatSanteAnimale>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Laiterie
        mb.Entity<Laiterie>().HasKey(l => l.IdLaiterie);
        mb.Entity<Laiterie>().HasIndex(l => l.CodeAgreage).IsUnique();

        // Eleveur
        mb.Entity<Eleveur>().HasKey(e => e.IdEleveur);
        mb.Entity<Eleveur>().HasIndex(e => e.NumeroCheptel).IsUnique();
        mb.Entity<Eleveur>()
            .HasOne(e => e.Laiterie)
            .WithMany(l => l.Eleveurs)
            .HasForeignKey(e => e.IdLaiterie);

        // TourneeRamassage
        mb.Entity<TourneeRamassage>().HasKey(t => t.IdTournee);

        // Client (générique — filières non-lait)
        mb.Entity<Client>().HasKey(c => c.IdClient);

        // Echantillon
        mb.Entity<Echantillon>().HasKey(e => e.IdEchantillon);
        mb.Entity<Echantillon>().HasIndex(e => e.CodeBarresAnonyme).IsUnique();
        mb.Entity<Echantillon>()
            .HasOne(e => e.Eleveur)
            .WithMany(el => el.Echantillons)
            .HasForeignKey(e => e.IdEleveur)
            .IsRequired(false);
        mb.Entity<Echantillon>()
            .HasOne(e => e.TourneeRamassage)
            .WithMany(t => t.Echantillons)
            .HasForeignKey(e => e.IdTournee)
            .IsRequired(false);
        mb.Entity<Echantillon>()
            .HasOne(e => e.Client)
            .WithMany(c => c.Echantillons)
            .HasForeignKey(e => e.IdClient)
            .IsRequired(false);

        // ResultatAnalyse (Lait — 1:1)
        mb.Entity<ResultatAnalyse>().HasKey(r => r.IdResultat);
        mb.Entity<ResultatAnalyse>()
            .HasOne(r => r.Echantillon)
            .WithOne(e => e.ResultatAnalyse)
            .HasForeignKey<ResultatAnalyse>(r => r.IdEchantillon);

        // ResultatBoisson (1:1)
        mb.Entity<ResultatBoisson>().HasKey(r => r.IdResBoisson);
        mb.Entity<ResultatBoisson>()
            .HasOne(r => r.Echantillon)
            .WithOne(e => e.ResultatBoisson)
            .HasForeignKey<ResultatBoisson>(r => r.IdEchantillon);

        // ResultatAgronomie (1:1)
        mb.Entity<ResultatAgronomie>().HasKey(r => r.IdResAgro);
        mb.Entity<ResultatAgronomie>()
            .HasOne(r => r.Echantillon)
            .WithOne(e => e.ResultatAgronomie)
            .HasForeignKey<ResultatAgronomie>(r => r.IdEchantillon);

        // ResultatSanteAnimale (1:1)
        mb.Entity<ResultatSanteAnimale>().HasKey(r => r.IdResSante);
        mb.Entity<ResultatSanteAnimale>()
            .HasOne(r => r.Echantillon)
            .WithOne(e => e.ResultatSanteAnimale)
            .HasForeignKey<ResultatSanteAnimale>(r => r.IdEchantillon);

        SeedData(mb);
    }

    private static void SeedData(ModelBuilder mb)
    {
        // ── Laiteries ──────────────────────────────────────────────
        mb.Entity<Laiterie>().HasData(
            new Laiterie { IdLaiterie = 1, RaisonSociale = "Laiterie Normandie SA", CodeAgreage = "FR-50-001", Adresse = "12 route du bocage, 50000 Saint-Lô", EmailContact = "contact@normandie-lait.fr" },
            new Laiterie { IdLaiterie = 2, RaisonSociale = "Coopérative Basse-Normandie", CodeAgreage = "FR-14-042", Adresse = "8 avenue des prés, 14000 Caen", EmailContact = "coop@basse-normandie.fr" }
        );

        // ── Éleveurs ───────────────────────────────────────────────
        mb.Entity<Eleveur>().HasData(
            new Eleveur { IdEleveur = 1, NumeroCheptel = "FR 50 112 233", NomExploitation = "EARL Lefevre", NomResponsable = "Jean Lefevre", Adresse = "La Ferme du Moulin, 50220 Ducey", Telephone = "0233456789", IdLaiterie = 1 },
            new Eleveur { IdEleveur = 2, NumeroCheptel = "FR 50 445 566", NomExploitation = "GAEC Dupont & Fils", NomResponsable = "Pierre Dupont", Adresse = "Hameau des Vaches, 50300 Avranches", Telephone = "0233998877", IdLaiterie = 1 },
            new Eleveur { IdEleveur = 3, NumeroCheptel = "FR 14 778 899", NomExploitation = "SCEA Martin", NomResponsable = "Claude Martin", Adresse = "Route de la Baie, 14400 Bayeux", Telephone = "0231567890", IdLaiterie = 2 },
            new Eleveur { IdEleveur = 4, NumeroCheptel = "FR 14 001 122", NomExploitation = "Exploitation Bernard", NomResponsable = "Marie Bernard", Adresse = "Les Pommiers, 14260 Aunay-sur-Odon", Telephone = "0231112233", IdLaiterie = 2 }
        );

        // ── Tournées ───────────────────────────────────────────────
        mb.Entity<TourneeRamassage>().HasData(
            new TourneeRamassage { IdTournee = 1, NomChauffeur = "Robert Morin", ImmatriculationCamion = "AB-123-CD", DateTournee = new DateOnly(2026, 6, 20), StatutTemperature = "Conforme" },
            new TourneeRamassage { IdTournee = 2, NomChauffeur = "Sylvie Petit", ImmatriculationCamion = "EF-456-GH", DateTournee = new DateOnly(2026, 6, 22), StatutTemperature = "Conforme" },
            new TourneeRamassage { IdTournee = 3, NomChauffeur = "Robert Morin", ImmatriculationCamion = "AB-123-CD", DateTournee = new DateOnly(2026, 6, 24), StatutTemperature = "Alerte" }
        );

        // ── Échantillons Lait ──────────────────────────────────────
        mb.Entity<Echantillon>().HasData(
            new Echantillon { IdEchantillon = 1, CodeBarresAnonyme = "EC-2026-0001", DatePrelevement = new DateTime(2026, 6, 20, 6, 30, 0), TemperatureReception = 3.8m, StatutAnalyse = "Validé", Filiere = "Lait", IdEleveur = 1, IdTournee = 1 },
            new Echantillon { IdEchantillon = 2, CodeBarresAnonyme = "EC-2026-0002", DatePrelevement = new DateTime(2026, 6, 20, 7, 15, 0), TemperatureReception = 3.5m, StatutAnalyse = "Validé", Filiere = "Lait", IdEleveur = 2, IdTournee = 1 },
            new Echantillon { IdEchantillon = 3, CodeBarresAnonyme = "EC-2026-0003", DatePrelevement = new DateTime(2026, 6, 22, 6, 45, 0), TemperatureReception = 4.0m, StatutAnalyse = "Validé", Filiere = "Lait", IdEleveur = 3, IdTournee = 2 },
            new Echantillon { IdEchantillon = 4, CodeBarresAnonyme = "EC-2026-0004", DatePrelevement = new DateTime(2026, 6, 24, 6, 00, 0), TemperatureReception = 5.2m, StatutAnalyse = "En attente", Filiere = "Lait", IdEleveur = 4, IdTournee = 3 },
            new Echantillon { IdEchantillon = 5, CodeBarresAnonyme = "EC-2026-0005", DatePrelevement = new DateTime(2026, 6, 24, 7, 30, 0), TemperatureReception = 3.2m, StatutAnalyse = "En cours", Filiere = "Lait", IdEleveur = 1, IdTournee = 3 }
        );

        // ── Résultats Lait ─────────────────────────────────────────
        mb.Entity<ResultatAnalyse>().HasData(
            new ResultatAnalyse { IdResultat = 1, IdEchantillon = 1, TauxButyreux = 38.50m, TauxProteique = 32.10m, CellulesSomatiques = 180000, GermesTotaux = 12000, PresenceInhibiteurs = "N", PointCongelation = -0.522m, DateValidation = new DateTime(2026, 6, 21, 10, 0, 0) },
            new ResultatAnalyse { IdResultat = 2, IdEchantillon = 2, TauxButyreux = 40.20m, TauxProteique = 33.40m, CellulesSomatiques = 250000, GermesTotaux = 8000, PresenceInhibiteurs = "N", PointCongelation = -0.519m, DateValidation = new DateTime(2026, 6, 21, 10, 5, 0) },
            new ResultatAnalyse { IdResultat = 3, IdEchantillon = 3, TauxButyreux = 36.80m, TauxProteique = 31.90m, CellulesSomatiques = 420000, GermesTotaux = 35000, PresenceInhibiteurs = "Y", PointCongelation = -0.517m, DateValidation = new DateTime(2026, 6, 23, 9, 30, 0) }
        );
        // Données non-Lait (Clients, Echantillons Boisson/Agronomie/Sante, résultats)
        // injectées au démarrage via Data/DbInitializer.cs pour éviter les contraintes SQLite
    }
}
