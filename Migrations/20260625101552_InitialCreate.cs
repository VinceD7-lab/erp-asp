using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ErpAsp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Laiteries",
                columns: table => new
                {
                    IdLaiterie = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RaisonSociale = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CodeAgreage = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Adresse = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    EmailContact = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Laiteries", x => x.IdLaiterie);
                });

            migrationBuilder.CreateTable(
                name: "TourneesRamassage",
                columns: table => new
                {
                    IdTournee = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NomChauffeur = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ImmatriculationCamion = table.Column<string>(type: "TEXT", maxLength: 15, nullable: true),
                    DateTournee = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    StatutTemperature = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourneesRamassage", x => x.IdTournee);
                });

            migrationBuilder.CreateTable(
                name: "Eleveurs",
                columns: table => new
                {
                    IdEleveur = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumeroCheptel = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    NomExploitation = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    NomResponsable = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Adresse = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Telephone = table.Column<string>(type: "TEXT", maxLength: 15, nullable: true),
                    IdLaiterie = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Eleveurs", x => x.IdEleveur);
                    table.ForeignKey(
                        name: "FK_Eleveurs_Laiteries_IdLaiterie",
                        column: x => x.IdLaiterie,
                        principalTable: "Laiteries",
                        principalColumn: "IdLaiterie",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Echantillons",
                columns: table => new
                {
                    IdEchantillon = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CodeBarresAnonyme = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DatePrelevement = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TemperatureReception = table.Column<decimal>(type: "TEXT", nullable: true),
                    StatutAnalyse = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    IdEleveur = table.Column<int>(type: "INTEGER", nullable: false),
                    IdTournee = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Echantillons", x => x.IdEchantillon);
                    table.ForeignKey(
                        name: "FK_Echantillons_Eleveurs_IdEleveur",
                        column: x => x.IdEleveur,
                        principalTable: "Eleveurs",
                        principalColumn: "IdEleveur",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Echantillons_TourneesRamassage_IdTournee",
                        column: x => x.IdTournee,
                        principalTable: "TourneesRamassage",
                        principalColumn: "IdTournee",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ResultatsAnalyses",
                columns: table => new
                {
                    IdResultat = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdEchantillon = table.Column<int>(type: "INTEGER", nullable: false),
                    TauxButyreux = table.Column<decimal>(type: "TEXT", nullable: true),
                    TauxProteique = table.Column<decimal>(type: "TEXT", nullable: true),
                    CellulesSomatiques = table.Column<int>(type: "INTEGER", nullable: true),
                    GermesTotaux = table.Column<int>(type: "INTEGER", nullable: true),
                    PresenceInhibiteurs = table.Column<string>(type: "TEXT", maxLength: 1, nullable: true),
                    PointCongelation = table.Column<decimal>(type: "TEXT", nullable: true),
                    DateValidation = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultatsAnalyses", x => x.IdResultat);
                    table.ForeignKey(
                        name: "FK_ResultatsAnalyses_Echantillons_IdEchantillon",
                        column: x => x.IdEchantillon,
                        principalTable: "Echantillons",
                        principalColumn: "IdEchantillon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Laiteries",
                columns: new[] { "IdLaiterie", "Adresse", "CodeAgreage", "EmailContact", "RaisonSociale" },
                values: new object[,]
                {
                    { 1, "12 route du bocage, 50000 Saint-Lô", "FR-50-001", "contact@normandie-lait.fr", "Laiterie Normandie SA" },
                    { 2, "8 avenue des prés, 14000 Caen", "FR-14-042", "coop@basse-normandie.fr", "Coopérative Basse-Normandie" }
                });

            migrationBuilder.InsertData(
                table: "TourneesRamassage",
                columns: new[] { "IdTournee", "DateTournee", "ImmatriculationCamion", "NomChauffeur", "StatutTemperature" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 6, 20), "AB-123-CD", "Robert Morin", "Conforme" },
                    { 2, new DateOnly(2026, 6, 22), "EF-456-GH", "Sylvie Petit", "Conforme" },
                    { 3, new DateOnly(2026, 6, 24), "AB-123-CD", "Robert Morin", "Alerte" }
                });

            migrationBuilder.InsertData(
                table: "Eleveurs",
                columns: new[] { "IdEleveur", "Adresse", "IdLaiterie", "NomExploitation", "NomResponsable", "NumeroCheptel", "Telephone" },
                values: new object[,]
                {
                    { 1, "La Ferme du Moulin, 50220 Ducey", 1, "EARL Lefevre", "Jean Lefevre", "FR 50 112 233", "0233456789" },
                    { 2, "Hameau des Vaches, 50300 Avranches", 1, "GAEC Dupont & Fils", "Pierre Dupont", "FR 50 445 566", "0233998877" },
                    { 3, "Route de la Baie, 14400 Bayeux", 2, "SCEA Martin", "Claude Martin", "FR 14 778 899", "0231567890" },
                    { 4, "Les Pommiers, 14260 Aunay-sur-Odon", 2, "Exploitation Bernard", "Marie Bernard", "FR 14 001 122", "0231112233" }
                });

            migrationBuilder.InsertData(
                table: "Echantillons",
                columns: new[] { "IdEchantillon", "CodeBarresAnonyme", "DatePrelevement", "IdEleveur", "IdTournee", "StatutAnalyse", "TemperatureReception" },
                values: new object[,]
                {
                    { 1, "EC-2026-0001", new DateTime(2026, 6, 20, 6, 30, 0, 0, DateTimeKind.Unspecified), 1, 1, "Validé", 3.8m },
                    { 2, "EC-2026-0002", new DateTime(2026, 6, 20, 7, 15, 0, 0, DateTimeKind.Unspecified), 2, 1, "Validé", 3.5m },
                    { 3, "EC-2026-0003", new DateTime(2026, 6, 22, 6, 45, 0, 0, DateTimeKind.Unspecified), 3, 2, "Validé", 4.0m },
                    { 4, "EC-2026-0004", new DateTime(2026, 6, 24, 6, 0, 0, 0, DateTimeKind.Unspecified), 4, 3, "En attente", 5.2m },
                    { 5, "EC-2026-0005", new DateTime(2026, 6, 24, 7, 30, 0, 0, DateTimeKind.Unspecified), 1, 3, "En cours", 3.2m }
                });

            migrationBuilder.InsertData(
                table: "ResultatsAnalyses",
                columns: new[] { "IdResultat", "CellulesSomatiques", "DateValidation", "GermesTotaux", "IdEchantillon", "PointCongelation", "PresenceInhibiteurs", "TauxButyreux", "TauxProteique" },
                values: new object[,]
                {
                    { 1, 180000, new DateTime(2026, 6, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), 12000, 1, -0.522m, "N", 38.50m, 32.10m },
                    { 2, 250000, new DateTime(2026, 6, 21, 10, 5, 0, 0, DateTimeKind.Unspecified), 8000, 2, -0.519m, "N", 40.20m, 33.40m },
                    { 3, 420000, new DateTime(2026, 6, 23, 9, 30, 0, 0, DateTimeKind.Unspecified), 35000, 3, -0.517m, "Y", 36.80m, 31.90m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Echantillons_CodeBarresAnonyme",
                table: "Echantillons",
                column: "CodeBarresAnonyme",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Echantillons_IdEleveur",
                table: "Echantillons",
                column: "IdEleveur");

            migrationBuilder.CreateIndex(
                name: "IX_Echantillons_IdTournee",
                table: "Echantillons",
                column: "IdTournee");

            migrationBuilder.CreateIndex(
                name: "IX_Eleveurs_IdLaiterie",
                table: "Eleveurs",
                column: "IdLaiterie");

            migrationBuilder.CreateIndex(
                name: "IX_Eleveurs_NumeroCheptel",
                table: "Eleveurs",
                column: "NumeroCheptel",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Laiteries_CodeAgreage",
                table: "Laiteries",
                column: "CodeAgreage",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResultatsAnalyses_IdEchantillon",
                table: "ResultatsAnalyses",
                column: "IdEchantillon",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResultatsAnalyses");

            migrationBuilder.DropTable(
                name: "Echantillons");

            migrationBuilder.DropTable(
                name: "Eleveurs");

            migrationBuilder.DropTable(
                name: "TourneesRamassage");

            migrationBuilder.DropTable(
                name: "Laiteries");
        }
    }
}
