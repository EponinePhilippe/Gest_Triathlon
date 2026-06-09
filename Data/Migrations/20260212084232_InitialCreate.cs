using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gest_Triathlon.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Libelle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Agemini = table.Column<int>(type: "int", nullable: false),
                    Agemaxi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Inscriptions",
                columns: table => new
                {
                    IdT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumDossard = table.Column<int>(type: "int", nullable: false),
                    DateInscription = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Forfait = table.Column<bool>(type: "bit", nullable: false),
                    Classement = table.Column<int>(type: "int", nullable: false),
                    NumLicence = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscriptions", x => x.IdT);
                });

            migrationBuilder.CreateTable(
                name: "Triathlons",
                columns: table => new
                {
                    IdT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LieuT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NomT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Triathlons", x => x.IdT);
                });

            migrationBuilder.CreateTable(
                name: "Types",
                columns: table => new
                {
                    CodeType = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LibelleType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LongNage = table.Column<int>(type: "int", nullable: false),
                    LongVelo = table.Column<int>(type: "int", nullable: false),
                    LongPied = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Types", x => x.CodeType);
                });

            migrationBuilder.CreateTable(
                name: "Triathletes",
                columns: table => new
                {
                    NumLicence = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sexe = table.Column<string>(type: "nvarchar(1)", nullable: false),
                    AdresseRue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresseCP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresseVille = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CategorieCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Triathletes", x => x.NumLicence);
                    table.ForeignKey(
                        name: "FK_Triathletes_Categories_CategorieCode",
                        column: x => x.CategorieCode,
                        principalTable: "Categories",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Triathletes_CategorieCode",
                table: "Triathletes",
                column: "CategorieCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inscriptions");

            migrationBuilder.DropTable(
                name: "Triathletes");

            migrationBuilder.DropTable(
                name: "Triathlons");

            migrationBuilder.DropTable(
                name: "Types");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
