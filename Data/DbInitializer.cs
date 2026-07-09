using ErpAsp.Models;
using Microsoft.EntityFrameworkCore;

namespace ErpAsp.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Clients.AnyAsync()) return;

        var clients = new List<Client>
        {
            new() { NomClient = "Cidrerie Perrine & Fils", TypeClient = "Artisan", Adresse = "Route du verger, 50700 Valognes", Telephone = "0233871234", Email = "perrine@cidrerie.fr" },
            new() { NomClient = "GAEC Céréales du Bocage", TypeClient = "Agriculteur", Adresse = "Hameau Saint-Pierre, 50200 Coutances", Telephone = "0233556677", Email = "bocage@gaec.fr" },
            new() { NomClient = "Cabinet Vétérinaire Lebrun", TypeClient = "Vétérinaire", Adresse = "8 rue de la République, 50000 Saint-Lô", Telephone = "0233112233", Email = "lebrun@vet.fr" }
        };
        db.Clients.AddRange(clients);
        await db.SaveChangesAsync();

        var clientBoisson = clients[0];
        var clientAgro = clients[1];
        var clientSante = clients[2];

        var echantillons = new List<Echantillon>
        {
            new() { CodeBarresAnonyme = "BO-2026-0001", DatePrelevement = new DateTime(2026, 6, 21, 9, 0, 0), TemperatureReception = 12.0m, StatutAnalyse = "Validé", Filiere = "Boisson", IdClient = clientBoisson.IdClient },
            new() { CodeBarresAnonyme = "BO-2026-0002", DatePrelevement = new DateTime(2026, 6, 23, 10, 30, 0), TemperatureReception = 10.5m, StatutAnalyse = "En attente", Filiere = "Boisson", IdClient = clientBoisson.IdClient },
            new() { CodeBarresAnonyme = "AG-2026-0001", DatePrelevement = new DateTime(2026, 6, 19, 8, 0, 0), StatutAnalyse = "Validé", Filiere = "Agronomie", IdClient = clientAgro.IdClient },
            new() { CodeBarresAnonyme = "AG-2026-0002", DatePrelevement = new DateTime(2026, 6, 25, 8, 0, 0), StatutAnalyse = "En attente", Filiere = "Agronomie", IdClient = clientAgro.IdClient },
            new() { CodeBarresAnonyme = "SA-2026-0001", DatePrelevement = new DateTime(2026, 6, 22, 14, 0, 0), StatutAnalyse = "Validé", Filiere = "Sante Animale", IdClient = clientSante.IdClient },
            new() { CodeBarresAnonyme = "SA-2026-0002", DatePrelevement = new DateTime(2026, 6, 24, 15, 0, 0), StatutAnalyse = "En attente", Filiere = "Sante Animale", IdClient = clientSante.IdClient }
        };
        db.Echantillons.AddRange(echantillons);
        await db.SaveChangesAsync();

        var eBoisson1 = echantillons[0];
        var eAgro1 = echantillons[2];
        var eSante1 = echantillons[4];

        db.ResultatsBoissons.Add(new ResultatBoisson
        {
            IdEchantillon = eBoisson1.IdEchantillon,
            TypeBoisson = "Cidre AOP Normandie",
            DegreAlcool = 5.2m,
            TauxSucresResiduels = 18.5m,
            AciditeTotale = 4.8m,
            PresenceCO2 = 3.2m,
            ConformiteEtiquetage = "Y",
            DateValidation = new DateTime(2026, 6, 22, 11, 0, 0)
        });
        db.ResultatsAgronomie.Add(new ResultatAgronomie
        {
            IdEchantillon = eAgro1.IdEchantillon,
            TypeSupport = "Sol de prairie",
            PhSol = 6.8m,
            MatiereOrganique = 3.2m,
            ReliquatAzoteN = 42.5m,
            PhosphoreP2O5 = 120.0m,
            PotassiumK2O = 185.0m,
            DateValidation = new DateTime(2026, 6, 20, 14, 0, 0)
        });
        db.ResultatsSanteAnimale.Add(new ResultatSanteAnimale
        {
            IdEchantillon = eSante1.IdEchantillon,
            EspeceCible = "Bovin",
            RecherchePathogene = "BVD (Diarrhée Virale Bovine)",
            MethodeAnalyse = "PCR",
            ValeurIndexSerologique = 0.042m,
            InterpretationBiologiste = "Négatif",
            DateValidation = new DateTime(2026, 6, 23, 16, 0, 0)
        });
        await db.SaveChangesAsync();
    }
}
