using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ErpAsp.Migrations
{
    /// <inheritdoc />
    public partial class ExtensionMultiFilieres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Echantillons_Eleveurs_IdEleveur",
                table: "Echantillons");

            migrationBuilder.DropForeignKey(
                name: "FK_Echantillons_TourneesRamassage_IdTournee",
                table: "Echantillons");

            migrationBuilder.AlterColumn<int>(
                name: "IdTournee",
                table: "Echantillons",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "IdEleveur",
                table: "Echantillons",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<string>(
                name: "Filiere",
                table: "Echantillons",
                type: "TEXT",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "IdClient",
                table: "Echantillons",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    IdClient = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NomClient = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TypeClient = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Adresse = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Telephone = table.Column<string>(type: "TEXT", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.IdClient);
                });

            migrationBuilder.CreateTable(
                name: "ResultatsAgronomie",
                columns: table => new
                {
                    IdResAgro = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdEchantillon = table.Column<int>(type: "INTEGER", nullable: false),
                    TypeSupport = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    PhSol = table.Column<decimal>(type: "TEXT", nullable: true),
                    MatiereOrganique = table.Column<decimal>(type: "TEXT", nullable: true),
                    ReliquatAzoteN = table.Column<decimal>(type: "TEXT", nullable: true),
                    PhosphoreP2O5 = table.Column<decimal>(type: "TEXT", nullable: true),
                    PotassiumK2O = table.Column<decimal>(type: "TEXT", nullable: true),
                    ValeurUclFourrage = table.Column<decimal>(type: "TEXT", nullable: true),
                    DateValidation = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultatsAgronomie", x => x.IdResAgro);
                    table.ForeignKey(
                        name: "FK_ResultatsAgronomie_Echantillons_IdEchantillon",
                        column: x => x.IdEchantillon,
                        principalTable: "Echantillons",
                        principalColumn: "IdEchantillon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ResultatsBoissons",
                columns: table => new
                {
                    IdResBoisson = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdEchantillon = table.Column<int>(type: "INTEGER", nullable: false),
                    TypeBoisson = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    DegreAlcool = table.Column<decimal>(type: "TEXT", nullable: true),
                    TauxSucresResiduels = table.Column<decimal>(type: "TEXT", nullable: true),
                    AciditeTotale = table.Column<decimal>(type: "TEXT", nullable: true),
                    PresenceCO2 = table.Column<decimal>(type: "TEXT", nullable: true),
                    ConformiteEtiquetage = table.Column<string>(type: "TEXT", maxLength: 1, nullable: true),
                    DateValidation = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultatsBoissons", x => x.IdResBoisson);
                    table.ForeignKey(
                        name: "FK_ResultatsBoissons_Echantillons_IdEchantillon",
                        column: x => x.IdEchantillon,
                        principalTable: "Echantillons",
                        principalColumn: "IdEchantillon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ResultatsSanteAnimale",
                columns: table => new
                {
                    IdResSante = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdEchantillon = table.Column<int>(type: "INTEGER", nullable: false),
                    EspeceCible = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    RecherchePathogene = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    MethodeAnalyse = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    ValeurIndexSerologique = table.Column<decimal>(type: "TEXT", nullable: true),
                    InterpretationBiologiste = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    DateValidation = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultatsSanteAnimale", x => x.IdResSante);
                    table.ForeignKey(
                        name: "FK_ResultatsSanteAnimale_Echantillons_IdEchantillon",
                        column: x => x.IdEchantillon,
                        principalTable: "Echantillons",
                        principalColumn: "IdEchantillon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Echantillons",
                keyColumn: "IdEchantillon",
                keyValue: 1,
                columns: new[] { "Filiere", "IdClient" },
                values: new object[] { "Lait", null });

            migrationBuilder.UpdateData(
                table: "Echantillons",
                keyColumn: "IdEchantillon",
                keyValue: 2,
                columns: new[] { "Filiere", "IdClient" },
                values: new object[] { "Lait", null });

            migrationBuilder.UpdateData(
                table: "Echantillons",
                keyColumn: "IdEchantillon",
                keyValue: 3,
                columns: new[] { "Filiere", "IdClient" },
                values: new object[] { "Lait", null });

            migrationBuilder.UpdateData(
                table: "Echantillons",
                keyColumn: "IdEchantillon",
                keyValue: 4,
                columns: new[] { "Filiere", "IdClient" },
                values: new object[] { "Lait", null });

            migrationBuilder.UpdateData(
                table: "Echantillons",
                keyColumn: "IdEchantillon",
                keyValue: 5,
                columns: new[] { "Filiere", "IdClient" },
                values: new object[] { "Lait", null });

            migrationBuilder.CreateIndex(
                name: "IX_Echantillons_IdClient",
                table: "Echantillons",
                column: "IdClient");

            migrationBuilder.CreateIndex(
                name: "IX_ResultatsAgronomie_IdEchantillon",
                table: "ResultatsAgronomie",
                column: "IdEchantillon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResultatsBoissons_IdEchantillon",
                table: "ResultatsBoissons",
                column: "IdEchantillon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResultatsSanteAnimale_IdEchantillon",
                table: "ResultatsSanteAnimale",
                column: "IdEchantillon",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Echantillons_Clients_IdClient",
                table: "Echantillons",
                column: "IdClient",
                principalTable: "Clients",
                principalColumn: "IdClient");

            migrationBuilder.AddForeignKey(
                name: "FK_Echantillons_Eleveurs_IdEleveur",
                table: "Echantillons",
                column: "IdEleveur",
                principalTable: "Eleveurs",
                principalColumn: "IdEleveur");

            migrationBuilder.AddForeignKey(
                name: "FK_Echantillons_TourneesRamassage_IdTournee",
                table: "Echantillons",
                column: "IdTournee",
                principalTable: "TourneesRamassage",
                principalColumn: "IdTournee");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Echantillons_Clients_IdClient",
                table: "Echantillons");

            migrationBuilder.DropForeignKey(
                name: "FK_Echantillons_Eleveurs_IdEleveur",
                table: "Echantillons");

            migrationBuilder.DropForeignKey(
                name: "FK_Echantillons_TourneesRamassage_IdTournee",
                table: "Echantillons");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "ResultatsAgronomie");

            migrationBuilder.DropTable(
                name: "ResultatsBoissons");

            migrationBuilder.DropTable(
                name: "ResultatsSanteAnimale");

            migrationBuilder.DropIndex(
                name: "IX_Echantillons_IdClient",
                table: "Echantillons");

            migrationBuilder.DropColumn(
                name: "Filiere",
                table: "Echantillons");

            migrationBuilder.DropColumn(
                name: "IdClient",
                table: "Echantillons");

            migrationBuilder.AlterColumn<int>(
                name: "IdTournee",
                table: "Echantillons",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdEleveur",
                table: "Echantillons",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Echantillons_Eleveurs_IdEleveur",
                table: "Echantillons",
                column: "IdEleveur",
                principalTable: "Eleveurs",
                principalColumn: "IdEleveur",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Echantillons_TourneesRamassage_IdTournee",
                table: "Echantillons",
                column: "IdTournee",
                principalTable: "TourneesRamassage",
                principalColumn: "IdTournee",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
