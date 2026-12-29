using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCareApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(name: "PersonneSequence");

            migrationBuilder.CreateTable(
                name: "Proprietaires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [PersonneSequence]"),
                    Nom = table.Column<string>(type: "nvarchar(60)", nullable: false, maxLength: 60),
                    Prenom = table.Column<string>(type: "nvarchar(60)", nullable: false, maxLength: 60),
                    Telephone = table.Column<string>(type: "nvarchar(20)", nullable: false, maxLength: 20),
                    Email = table.Column<string>(type: "nvarchar(120)", nullable: false, maxLength: 120),
                    Adresse = table.Column<string>(type: "nvarchar(200)", nullable: false, maxLength: 200),
                    DateInscription = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proprietaires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Veterinaires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [PersonneSequence]"),
                    Nom = table.Column<string>(type: "nvarchar(60)", nullable: false, maxLength: 60),
                    Prenom = table.Column<string>(type: "nvarchar(60)", nullable: false, maxLength: 60),
                    Telephone = table.Column<string>(type: "nvarchar(20)", nullable: false, maxLength: 20),
                    Email = table.Column<string>(type: "nvarchar(120)", nullable: false, maxLength: 120),
                    Matricule = table.Column<string>(type: "nvarchar(30)", nullable: false, maxLength: 30),
                    Specialite = table.Column<string>(type: "nvarchar(80)", nullable: false, maxLength: 80)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinaires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Animaux",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(60)", nullable: false, maxLength: 60),
                    Espece = table.Column<string>(type: "nvarchar(40)", nullable: false, maxLength: 40),
                    Race = table.Column<string>(type: "nvarchar(60)", nullable: true, maxLength: 60),
                    DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PoidsKg = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    NumeroPuce = table.Column<string>(type: "nvarchar(30)", nullable: true, maxLength: 30),
                    ProprietaireId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animaux", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Animaux_Proprietaires_ProprietaireId",
                        column: x => x.ProprietaireId,
                        principalTable: "Proprietaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Consultations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    VeterinaireId = table.Column<int>(type: "int", nullable: false),
                    DateHeure = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motif = table.Column<string>(type: "nvarchar(250)", nullable: false, maxLength: 250),
                    Diagnostic = table.Column<string>(type: "nvarchar(1000)", nullable: true, maxLength: 1000),
                    Traitement = table.Column<string>(type: "nvarchar(1000)", nullable: true, maxLength: 1000),
                    MontantTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consultations_Animaux_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animaux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consultations_Veterinaires_VeterinaireId",
                        column: x => x.VeterinaireId,
                        principalTable: "Veterinaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(name: "IX_Animaux_NumeroPuce", table: "Animaux", column: "NumeroPuce", unique: true, filter: "[NumeroPuce] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_Animaux_ProprietaireId", table: "Animaux", column: "ProprietaireId");
            migrationBuilder.CreateIndex(name: "IX_Consultations_AnimalId", table: "Consultations", column: "AnimalId");
            migrationBuilder.CreateIndex(name: "IX_Consultations_VeterinaireId", table: "Consultations", column: "VeterinaireId");
            migrationBuilder.CreateIndex(name: "IX_Veterinaires_Matricule", table: "Veterinaires", column: "Matricule", unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Consultations");
            migrationBuilder.DropTable(name: "Animaux");
            migrationBuilder.DropTable(name: "Veterinaires");
            migrationBuilder.DropTable(name: "Proprietaires");
            migrationBuilder.DropSequence(name: "PersonneSequence");
        }
    }
}
