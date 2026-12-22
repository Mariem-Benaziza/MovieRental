using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieRental.Migrations.Catalog
{
    /// <summary>
    /// TP3 - SEED du catalogue.
    /// Genre.Id passe de int (IDENTITY) à Guid. SQL Server refuse un ALTER COLUMN
    /// int IDENTITY -> uniqueidentifier : la migration générée par EF a donc été
    /// corrigée à la main pour SUPPRIMER puis RECRÉER les tables Genres et Movies,
    /// avant d'insérer les données initiales (HasData).
    /// </summary>
    public partial class SeedCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Movies");
            migrationBuilder.DropTable(name: "Genres");

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GenreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movies_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreId",
                table: "Movies",
                column: "GenreId");

            // InsertData générerait "SET IDENTITY_INSERT [Genres] ON" (EF se base sur l'ancien
            // schéma où Id était IDENTITY) alors que la nouvelle table n'a plus de colonne
            // IDENTITY -> on insère les genres (genres.json) en SQL direct.
            migrationBuilder.Sql(@"
INSERT INTO [Genres] ([Id], [Name]) VALUES
    ('3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c', N'Science-fiction'),
    ('79e6f638-d7e7-4f63-8365-f172cb925381', N'Drame'),
    ('84ca0bcd-082c-49cb-aa77-ea2f1f5f8285', N'Action');");

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "GenreId", "IsAvailable", "Name" },
                values: new object[,]
                {
                    { 1, new Guid("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c"), true, "Inception" },
                    { 2, new Guid("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285"), true, "Gladiator" },
                    { 3, new Guid("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c"), true, "Interstellar" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Retour à la version TP2 (Id int) : suppression puis recréation
            migrationBuilder.DropTable(name: "Movies");
            migrationBuilder.DropTable(name: "Genres");

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenreId = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movies_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreId",
                table: "Movies",
                column: "GenreId");

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Action" },
                    { 2, "Drame" },
                    { 3, "Comédie" }
                });
        }
    }
}
