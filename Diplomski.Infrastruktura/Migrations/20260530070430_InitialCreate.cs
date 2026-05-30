using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Klubovi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naziv = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Grad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Drzava = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Adresa = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PostanskiBroj = table.Column<int>(type: "integer", nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    BrojTelefona = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Trener = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    KreiranoU = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AzuriranjeU = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klubovi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sezone",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naziv = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Aktivna = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sezone", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UzrasneKategorijeTemplate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naziv = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Disciplina = table.Column<int>(type: "integer", nullable: false),
                    Redosled = table.Column<int>(type: "integer", nullable: false),
                    DozvoljeneKlase = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UzrasneKategorijeTemplate", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Korisnici",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KorisnikIme = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LozinkaHash = table.Column<string>(type: "text", nullable: false),
                    Uloga = table.Column<int>(type: "integer", nullable: false),
                    KlubId = table.Column<int>(type: "integer", nullable: true),
                    KreiranoU = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AzuriranjeU = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Korisnici", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Korisnici_Klubovi_KlubId",
                        column: x => x.KlubId,
                        principalTable: "Klubovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Takmicari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KlubId = table.Column<int>(type: "integer", nullable: false),
                    Ime = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Prezime = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DatumRodjenja = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Pol = table.Column<int>(type: "integer", nullable: false),
                    Tezina = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    Pojas = table.Column<int>(type: "integer", nullable: false),
                    Obrisan = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    KreiranoU = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AzuriranjeU = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Takmicari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Takmicari_Klubovi_KlubId",
                        column: x => x.KlubId,
                        principalTable: "Klubovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Turniri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naziv = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Opis = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Grad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Drzava = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Adresa = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MestoOdrzavanja = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DatumPocetkaPrijave = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DatumZavrsetkaPrijave = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DatumOdrzavanja = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DuzinaTrajanja = table.Column<int>(type: "integer", nullable: false),
                    Organizator = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OrganizatorKlub = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    KontaktTelefon = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    KontenzacijaPojedinacne = table.Column<int>(type: "integer", nullable: false),
                    KontenzacijaEkipne = table.Column<int>(type: "integer", nullable: false),
                    Valuta = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PodnosilacKlubId = table.Column<int>(type: "integer", nullable: true),
                    SezonaId = table.Column<int>(type: "integer", nullable: true),
                    TipTakmicenja = table.Column<int>(type: "integer", nullable: false),
                    Obrisan = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    KreiranoU = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    AzuriranjeU = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    KlubId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turniri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Turniri_Klubovi_KlubId",
                        column: x => x.KlubId,
                        principalTable: "Klubovi",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Turniri_Sezone_SezonaId",
                        column: x => x.SezonaId,
                        principalTable: "Sezone",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "UzrasneKategorije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SezonaId = table.Column<int>(type: "integer", nullable: false),
                    Naziv = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Disciplina = table.Column<int>(type: "integer", nullable: false),
                    GodisteMin = table.Column<int>(type: "integer", nullable: true),
                    GodisteMax = table.Column<int>(type: "integer", nullable: true),
                    Redosled = table.Column<int>(type: "integer", nullable: false),
                    TemplateId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UzrasneKategorije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UzrasneKategorije_Sezone_SezonaId",
                        column: x => x.SezonaId,
                        principalTable: "Sezone",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UzrasneKategorije_UzrasneKategorijeTemplate_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "UzrasneKategorijeTemplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TurnirOrganizatori",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TurnirId = table.Column<int>(type: "integer", nullable: false),
                    KorisnikId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TurnirOrganizatori", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TurnirOrganizatori_Korisnici_KorisnikId",
                        column: x => x.KorisnikId,
                        principalTable: "Korisnici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TurnirOrganizatori_Turniri_TurnirId",
                        column: x => x.TurnirId,
                        principalTable: "Turniri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TurnirTakmicari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TurnirId = table.Column<int>(type: "integer", nullable: false),
                    TakmicarId = table.Column<int>(type: "integer", nullable: false),
                    TipPrijave = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TurnirTakmicari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TurnirTakmicari_Takmicari_TakmicarId",
                        column: x => x.TakmicarId,
                        principalTable: "Takmicari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TurnirTakmicari_Turniri_TurnirId",
                        column: x => x.TurnirId,
                        principalTable: "Turniri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Zreb",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TurnirId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zreb", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zreb_Turniri_TurnirId",
                        column: x => x.TurnirId,
                        principalTable: "Turniri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ekipe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Naziv = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    KlubId = table.Column<int>(type: "integer", nullable: false),
                    TurnirId = table.Column<int>(type: "integer", nullable: false),
                    TipPrijave = table.Column<int>(type: "integer", nullable: false),
                    Pol = table.Column<int>(type: "integer", nullable: false),
                    UzrasnaKategorijaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ekipe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ekipe_Klubovi_KlubId",
                        column: x => x.KlubId,
                        principalTable: "Klubovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ekipe_Turniri_TurnirId",
                        column: x => x.TurnirId,
                        principalTable: "Turniri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ekipe_UzrasneKategorije_UzrasnaKategorijaId",
                        column: x => x.UzrasnaKategorijaId,
                        principalTable: "UzrasneKategorije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KataKategorije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SezonaId = table.Column<int>(type: "integer", nullable: false),
                    UzrasnaKategorijaId = table.Column<int>(type: "integer", nullable: false),
                    TipTakmicenja = table.Column<int>(type: "integer", nullable: false),
                    Apsolutno = table.Column<bool>(type: "boolean", nullable: false),
                    Ekipno = table.Column<bool>(type: "boolean", nullable: false),
                    Oznaka = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Redosled = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KataKategorije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KataKategorije_Sezone_SezonaId",
                        column: x => x.SezonaId,
                        principalTable: "Sezone",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KataKategorije_UzrasneKategorije_UzrasnaKategorijaId",
                        column: x => x.UzrasnaKategorijaId,
                        principalTable: "UzrasneKategorije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TezinskeKategorije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SezonaId = table.Column<int>(type: "integer", nullable: false),
                    UzrasnaKategorijaId = table.Column<int>(type: "integer", nullable: false),
                    Pol = table.Column<int>(type: "integer", nullable: false),
                    TipTakmicenja = table.Column<int>(type: "integer", nullable: false),
                    Klasa = table.Column<int>(type: "integer", nullable: true),
                    Oznaka = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    GranicaDo = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    Redosled = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TezinskeKategorije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TezinskeKategorije_Sezone_SezonaId",
                        column: x => x.SezonaId,
                        principalTable: "Sezone",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TezinskeKategorije_UzrasneKategorije_UzrasnaKategorijaId",
                        column: x => x.UzrasnaKategorijaId,
                        principalTable: "UzrasneKategorije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ZrebKategorija",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ZrebId = table.Column<int>(type: "integer", nullable: false),
                    Naziv = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZrebKategorija", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZrebKategorija_Zreb_ZrebId",
                        column: x => x.ZrebId,
                        principalTable: "Zreb",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EkipaTakmicari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EkipaId = table.Column<int>(type: "integer", nullable: false),
                    TakmicarId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EkipaTakmicari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EkipaTakmicari_Ekipe_EkipaId",
                        column: x => x.EkipaId,
                        principalTable: "Ekipe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EkipaTakmicari_Takmicari_TakmicarId",
                        column: x => x.TakmicarId,
                        principalTable: "Takmicari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KataKategorijaKlase",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KataKategorijaId = table.Column<int>(type: "integer", nullable: false),
                    Klasa = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KataKategorijaKlase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KataKategorijaKlase_KataKategorije_KataKategorijaId",
                        column: x => x.KataKategorijaId,
                        principalTable: "KataKategorije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrijaveZrebanja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ZrebKategorijaId = table.Column<int>(type: "integer", nullable: false),
                    TakmicarId = table.Column<int>(type: "integer", nullable: false),
                    Pozicija = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrijaveZrebanja", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrijaveZrebanja_Takmicari_TakmicarId",
                        column: x => x.TakmicarId,
                        principalTable: "Takmicari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrijaveZrebanja_ZrebKategorija_ZrebKategorijaId",
                        column: x => x.ZrebKategorijaId,
                        principalTable: "ZrebKategorija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeceviZrebanja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ZrebKategorijaId = table.Column<int>(type: "integer", nullable: false),
                    Noga = table.Column<int>(type: "integer", nullable: true),
                    Runda = table.Column<int>(type: "integer", nullable: false),
                    BrojMecaURundi = table.Column<int>(type: "integer", nullable: false),
                    Takmicar1Id = table.Column<int>(type: "integer", nullable: true),
                    Takmicar1JeBye = table.Column<bool>(type: "boolean", nullable: false),
                    Takmicar2Id = table.Column<int>(type: "integer", nullable: true),
                    Takmicar2JeBye = table.Column<bool>(type: "boolean", nullable: false),
                    PobednikId = table.Column<int>(type: "integer", nullable: true),
                    JeTreceMesto = table.Column<bool>(type: "boolean", nullable: false),
                    JeFinale = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeceviZrebanja", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeceviZrebanja_PrijaveZrebanja_PobednikId",
                        column: x => x.PobednikId,
                        principalTable: "PrijaveZrebanja",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MeceviZrebanja_PrijaveZrebanja_Takmicar1Id",
                        column: x => x.Takmicar1Id,
                        principalTable: "PrijaveZrebanja",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MeceviZrebanja_PrijaveZrebanja_Takmicar2Id",
                        column: x => x.Takmicar2Id,
                        principalTable: "PrijaveZrebanja",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MeceviZrebanja_ZrebKategorija_ZrebKategorijaId",
                        column: x => x.ZrebKategorijaId,
                        principalTable: "ZrebKategorija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Klubovi",
                columns: new[] { "Id", "Adresa", "AzuriranjeU", "BrojTelefona", "Drzava", "Email", "Grad", "KreiranoU", "Naziv", "PostanskiBroj", "Trener" },
                values: new object[,]
                {
                    { 1, "Bul. Milutina Milankovića 18", null, "+381 11 123-4567", "Srbija", "info@judoklubbeograda.rs", "Beograd", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Judo Klub Beograda", 11000, "Marko Marković" },
                    { 2, "Gospodska 15", null, "+381 21 456-7890", "Srbija", "kontakt@karatevojin.rs", "Novi Sad", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karate Klub Vojin", 21000, "Ana Anić" },
                    { 3, "Oktobarskog ustanka 25", null, "+381 18 789-0123", "Srbija", "info@taekwondoenergija.rs", "Niš", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Taekwondo Klub Energija", 18000, "Ivan Ivanović" },
                    { 4, "Cara Dušana 45", null, "+381 11 234-5678", "Srbija", "academy@bjj-beograd.rs", "Beograd", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "BJJ Academy Beograd", 11000, "Petar Petrović" },
                    { 5, "Svetog Save 30", null, "+381 34 345-6789", "Srbija", "contact@kickboxing-thunder.rs", "Kragujevac", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kickboxing Club Thunder", 34000, "Stefan Stefanović" },
                    { 6, "Moše Pijade 12", null, "+381 32 456-7890", "Srbija", "borci@kempo-cacak.rs", "Čačak", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kempo Klub Borci", 32000, "Miroslav Mirić" },
                    { 7, "Bul. revolucije 78", null, "+381 11 567-8901", "Srbija", "sambo@sambo-bg.rs", "Beograd", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sambo Klub Beograd", 11000, "Aleksandar Aleksić" },
                    { 8, "Nemanjina 88", null, "+381 11 678-9012", "Srbija", "info@usuklub.rs", "Beograd", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ušu Klub Beograd", 11000, "Dragan Dragić" },
                    { 9, "Cara Hadžibulata 55", null, "+381 11 789-0123", "Srbija", "warriors@mmaacademy.rs", "Zemun", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "MMA Academy Warriors", 11080, "Filip Filipović" },
                    { 10, "Korzo 20", null, "+381 24 890-1234", "Srbija", "zmaj@wushu-subotica.rs", "Subotica", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wushu Klub Zmaj", 24000, "Vladimir Vladimirović" }
                });

            migrationBuilder.InsertData(
                table: "Turniri",
                columns: new[] { "Id", "Adresa", "AzuriranjeU", "DatumOdrzavanja", "DatumPocetkaPrijave", "DatumZavrsetkaPrijave", "Drzava", "DuzinaTrajanja", "Email", "Grad", "KlubId", "KontaktTelefon", "KontenzacijaEkipne", "KontenzacijaPojedinacne", "KreiranoU", "MestoOdrzavanja", "Naziv", "Opis", "Organizator", "OrganizatorKlub", "PodnosilacKlubId", "SezonaId", "Status", "TipTakmicenja", "Valuta" },
                values: new object[,]
                {
                    { 1, "Stadion Partizana", null, new DateTime(2026, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Srbija", 3, "svetsko2026@judosrb.rs", "Beograd", null, "+381 11 100-0001", 800, 500, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hala Pionir", "Svetsko Prvenstvo Judo 2026", "Međunarodno svetsko takmičenje iz judoa za sve kategorije", "Judo Savez Srbije", "Judo Klub Beograda", null, null, 1, 0, 0 },
                    { 2, "Arena Štark", null, new DateTime(2026, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Srbija", 2, "balkan2026@karate.rs", "Novi Sad", null, "+381 21 200-0002", 500, 300, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dvorana Arena Štark", "Balkansko Karate Prvenstvo 2026", "Takmičenje karate sportista sa Balkana, sve kategorije", "Karate Savez Balkana", "Karate Klub Vojin", null, null, 1, 0, 0 },
                    { 3, "Trg Slobode 1", null, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Srbija", 1, "malikup2026@karate.rs", "Kragujevac", null, "+381 34 300-0003", 350, 200, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sportska hala Šumadija", "Mali Karate Kup 2026", "Gradski karate kup sa pojedinačnim borbama i katom, seniorske kategorije", "Karate Savez Srbije", "Kickboxing Club Thunder", null, null, 3, 1, 0 }
                });

            migrationBuilder.InsertData(
                table: "Takmicari",
                columns: new[] { "Id", "AzuriranjeU", "DatumRodjenja", "Ime", "KlubId", "KreiranoU", "Pojas", "Pol", "Prezime", "Tezina" },
                values: new object[,]
                {
                    { 1, null, new DateTime(1993, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Dragić", 61.01m },
                    { 2, null, new DateTime(1994, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Slobodanović", 60.59m },
                    { 3, null, new DateTime(2000, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Petrović", 42.83m },
                    { 4, null, new DateTime(1991, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Ivanović", 96.41m },
                    { 5, null, new DateTime(1993, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Bojanić", 112.50m },
                    { 6, null, new DateTime(1996, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Marković", 86.65m },
                    { 7, null, new DateTime(2005, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Zoranović", 70.77m },
                    { 8, null, new DateTime(2003, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Slobodanović", 49.21m },
                    { 9, null, new DateTime(1993, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Veljković", 43.56m },
                    { 10, null, new DateTime(2004, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Nikolić", 90.28m },
                    { 11, null, new DateTime(1991, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Stefanović", 97.45m },
                    { 12, null, new DateTime(1999, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Slobodanović", 81.08m },
                    { 13, null, new DateTime(1990, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Marković", 45.10m },
                    { 14, null, new DateTime(1999, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Šaš", 70.03m },
                    { 15, null, new DateTime(1999, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Ivanović", 103.38m },
                    { 16, null, new DateTime(2002, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Šaš", 98.81m },
                    { 17, null, new DateTime(2004, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Stefanović", 52.99m },
                    { 18, null, new DateTime(1993, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Slobodanović", 50.78m },
                    { 19, null, new DateTime(2006, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Milošević", 93.76m },
                    { 20, null, new DateTime(2003, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Milošević", 41.94m },
                    { 21, null, new DateTime(1995, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Petrović", 43.08m },
                    { 22, null, new DateTime(2010, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Anić", 49.71m },
                    { 23, null, new DateTime(2007, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Slobodanović", 40.72m },
                    { 24, null, new DateTime(2009, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Petrović", 107.62m },
                    { 25, null, new DateTime(1994, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Veljković", 63.78m },
                    { 26, null, new DateTime(2010, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Milošević", 102.53m },
                    { 27, null, new DateTime(2001, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Stefanović", 84.50m },
                    { 28, null, new DateTime(2008, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Aleksić", 75.59m },
                    { 29, null, new DateTime(2009, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Radovanović", 104.83m },
                    { 30, null, new DateTime(2009, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Ivanović", 97.61m },
                    { 31, null, new DateTime(2009, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Anić", 117.11m },
                    { 32, null, new DateTime(2002, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Radovanović", 115.39m },
                    { 33, null, new DateTime(2001, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Aleksić", 104.34m },
                    { 34, null, new DateTime(1995, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Ivanović", 58.28m },
                    { 35, null, new DateTime(2006, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Nikolić", 110.41m },
                    { 36, null, new DateTime(2008, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Nikolić", 117.54m },
                    { 37, null, new DateTime(2000, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Veljković", 96.66m },
                    { 38, null, new DateTime(2005, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Dragić", 56.03m },
                    { 39, null, new DateTime(2009, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Ivanović", 44.18m },
                    { 40, null, new DateTime(1996, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Ivanović", 61.65m },
                    { 41, null, new DateTime(2003, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Slobodanović", 119.95m },
                    { 42, null, new DateTime(2009, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Ivanović", 87.44m },
                    { 43, null, new DateTime(1999, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Anić", 110.45m },
                    { 44, null, new DateTime(1990, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Šaš", 63.87m },
                    { 45, null, new DateTime(2004, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Nikolić", 92.44m },
                    { 46, null, new DateTime(1990, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Slobodanović", 67.26m },
                    { 47, null, new DateTime(1997, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Dragić", 67.51m },
                    { 48, null, new DateTime(1996, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Veljković", 93.22m },
                    { 49, null, new DateTime(2010, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Stefanović", 68.11m },
                    { 50, null, new DateTime(1993, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Ivanović", 91.52m },
                    { 51, null, new DateTime(1994, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Veljković", 91.35m },
                    { 52, null, new DateTime(1998, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Veljković", 74.28m },
                    { 53, null, new DateTime(2004, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Radovanović", 72.91m },
                    { 54, null, new DateTime(1996, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Petrović", 83.23m },
                    { 55, null, new DateTime(2005, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Radovanović", 76.12m },
                    { 56, null, new DateTime(1998, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Marković", 73.61m },
                    { 57, null, new DateTime(2010, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Marković", 76.90m },
                    { 58, null, new DateTime(1992, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Nikolić", 55.07m },
                    { 59, null, new DateTime(2000, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Milošević", 56.67m },
                    { 60, null, new DateTime(2007, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Veljković", 80.40m },
                    { 61, null, new DateTime(2003, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Šaš", 113.56m },
                    { 62, null, new DateTime(1997, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Ivanović", 48.76m },
                    { 63, null, new DateTime(2009, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Petrović", 106.17m },
                    { 64, null, new DateTime(2006, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Anić", 63.08m },
                    { 65, null, new DateTime(1991, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Veljković", 82.43m },
                    { 66, null, new DateTime(2004, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Šaš", 111.19m },
                    { 67, null, new DateTime(2007, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Slobodanović", 115.32m },
                    { 68, null, new DateTime(2009, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Slobodanović", 107.83m },
                    { 69, null, new DateTime(2007, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Zoranović", 75.51m },
                    { 70, null, new DateTime(1997, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Zoranović", 86.03m },
                    { 71, null, new DateTime(1997, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Zoranović", 108.01m },
                    { 72, null, new DateTime(2008, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Anić", 80.99m },
                    { 73, null, new DateTime(1996, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Veljković", 50.37m },
                    { 74, null, new DateTime(1999, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Ivanović", 70.58m },
                    { 75, null, new DateTime(2000, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Milošević", 89.52m },
                    { 76, null, new DateTime(2009, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Šaš", 110.53m },
                    { 77, null, new DateTime(2007, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Nikolić", 109.78m },
                    { 78, null, new DateTime(2006, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Zoranović", 111.19m },
                    { 79, null, new DateTime(2002, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Veljković", 76.78m },
                    { 80, null, new DateTime(1997, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Stefanović", 51.22m },
                    { 81, null, new DateTime(1997, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Dragić", 77.48m },
                    { 82, null, new DateTime(1997, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Slobodanović", 105.16m },
                    { 83, null, new DateTime(1998, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Stefanović", 84.29m },
                    { 84, null, new DateTime(2005, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Aleksić", 88.27m },
                    { 85, null, new DateTime(1992, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Zoranović", 77.84m },
                    { 86, null, new DateTime(1996, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Anić", 97.71m },
                    { 87, null, new DateTime(1993, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Milošević", 90.36m },
                    { 88, null, new DateTime(2003, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Stefanović", 62.02m },
                    { 89, null, new DateTime(1993, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Anić", 57.97m },
                    { 90, null, new DateTime(1990, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Šaš", 75.31m },
                    { 91, null, new DateTime(2001, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Ivanović", 93.72m },
                    { 92, null, new DateTime(2008, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Radovanović", 109.41m },
                    { 93, null, new DateTime(1992, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Stefanović", 61.55m },
                    { 94, null, new DateTime(2003, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Ivanović", 90.17m },
                    { 95, null, new DateTime(2008, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Bojanić", 85.39m },
                    { 96, null, new DateTime(2009, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Marković", 63.33m },
                    { 97, null, new DateTime(1999, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Zoranović", 104.01m },
                    { 98, null, new DateTime(1990, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Ivanović", 43.83m },
                    { 99, null, new DateTime(2007, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Anić", 110.75m },
                    { 100, null, new DateTime(2005, 3, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Nikolić", 79.26m },
                    { 101, null, new DateTime(1994, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Dragić", 73.25m },
                    { 102, null, new DateTime(2004, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Bojanić", 41.21m },
                    { 103, null, new DateTime(2009, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Nikolić", 43.01m },
                    { 104, null, new DateTime(2000, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Nikolić", 117.44m },
                    { 105, null, new DateTime(2007, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Veljković", 45.08m },
                    { 106, null, new DateTime(2004, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Nikolić", 65.40m },
                    { 107, null, new DateTime(2007, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Ivanović", 40.52m },
                    { 108, null, new DateTime(2005, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Radovanović", 86.97m },
                    { 109, null, new DateTime(1997, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Ivanović", 77.87m },
                    { 110, null, new DateTime(2000, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Marković", 115.72m },
                    { 111, null, new DateTime(2002, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Anić", 83.06m },
                    { 112, null, new DateTime(2003, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Aleksić", 53.46m },
                    { 113, null, new DateTime(2002, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Marković", 116.11m },
                    { 114, null, new DateTime(1998, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Anić", 47.96m },
                    { 115, null, new DateTime(2010, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Šaš", 119.17m },
                    { 116, null, new DateTime(1998, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Nikolić", 46.15m },
                    { 117, null, new DateTime(2010, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Bojanić", 102.28m },
                    { 118, null, new DateTime(2001, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Slobodanović", 79.19m },
                    { 119, null, new DateTime(1995, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Bojanić", 51.01m },
                    { 120, null, new DateTime(1990, 3, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Anić", 97.16m },
                    { 121, null, new DateTime(2004, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Radovanović", 104.72m },
                    { 122, null, new DateTime(1994, 7, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Aleksić", 106.77m },
                    { 123, null, new DateTime(1990, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Slobodanović", 88.62m },
                    { 124, null, new DateTime(2008, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Stefanović", 81.94m },
                    { 125, null, new DateTime(2006, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Marković", 101.33m },
                    { 126, null, new DateTime(1994, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Šaš", 102.58m },
                    { 127, null, new DateTime(1997, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Zoranović", 42.82m },
                    { 128, null, new DateTime(1993, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Bojanić", 97.51m },
                    { 129, null, new DateTime(2004, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Anić", 68.12m },
                    { 130, null, new DateTime(2005, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Veljković", 59.25m },
                    { 131, null, new DateTime(2000, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Radovanović", 47.14m },
                    { 132, null, new DateTime(2001, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Milošević", 79.75m },
                    { 133, null, new DateTime(1994, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Stefanović", 64.84m },
                    { 134, null, new DateTime(1997, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Aleksić", 52.37m },
                    { 135, null, new DateTime(2000, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Zoranović", 70.74m },
                    { 136, null, new DateTime(1990, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Anić", 58.45m },
                    { 137, null, new DateTime(2007, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Ivanović", 119.67m },
                    { 138, null, new DateTime(1999, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Petrović", 60.30m },
                    { 139, null, new DateTime(1991, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Ivanović", 76.77m },
                    { 140, null, new DateTime(2001, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Dragić", 113.06m },
                    { 141, null, new DateTime(2003, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Zoranović", 94.74m },
                    { 142, null, new DateTime(2009, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Slobodanović", 48.91m },
                    { 143, null, new DateTime(2007, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Nikolić", 94.53m },
                    { 144, null, new DateTime(2000, 6, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Slobodanović", 68.83m },
                    { 145, null, new DateTime(1995, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Šaš", 88.69m },
                    { 146, null, new DateTime(1993, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Slobodanović", 109.03m },
                    { 147, null, new DateTime(1991, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Nikolić", 107.69m },
                    { 148, null, new DateTime(2001, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Radovanović", 91.55m },
                    { 149, null, new DateTime(1999, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Anić", 93.65m },
                    { 150, null, new DateTime(1991, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Stefanović", 80.86m },
                    { 151, null, new DateTime(1996, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Slobodanović", 47.91m },
                    { 152, null, new DateTime(1991, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Radovanović", 49.46m },
                    { 153, null, new DateTime(2009, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Stefanović", 112.95m },
                    { 154, null, new DateTime(2008, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Ivanović", 106.51m },
                    { 155, null, new DateTime(1990, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Šaš", 111.43m },
                    { 156, null, new DateTime(2000, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Dragić", 106.81m },
                    { 157, null, new DateTime(2010, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Anić", 99.92m },
                    { 158, null, new DateTime(1999, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Nikolić", 104.48m },
                    { 159, null, new DateTime(1993, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Radovanović", 110.61m },
                    { 160, null, new DateTime(2006, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Dragić", 111.84m },
                    { 161, null, new DateTime(1994, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Aleksić", 41.55m },
                    { 162, null, new DateTime(2007, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Milošević", 110.39m },
                    { 163, null, new DateTime(2006, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Zoranović", 77.54m },
                    { 164, null, new DateTime(1990, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Radovanović", 84.86m },
                    { 165, null, new DateTime(2002, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Slobodanović", 98.95m },
                    { 166, null, new DateTime(1998, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Aleksić", 65.17m },
                    { 167, null, new DateTime(1990, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Stefanović", 64.79m },
                    { 168, null, new DateTime(2009, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Nikolić", 51.42m },
                    { 169, null, new DateTime(1990, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Šaš", 56.76m },
                    { 170, null, new DateTime(2006, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Petrović", 70.90m },
                    { 171, null, new DateTime(1999, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Nikolić", 108.31m },
                    { 172, null, new DateTime(2008, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Šaš", 102.14m },
                    { 173, null, new DateTime(2008, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Veljković", 45.89m },
                    { 174, null, new DateTime(2001, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Anić", 98.95m },
                    { 175, null, new DateTime(1994, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Nikolić", 91.63m },
                    { 176, null, new DateTime(1997, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Ivanović", 103.50m },
                    { 177, null, new DateTime(2005, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Zoranović", 81.47m },
                    { 178, null, new DateTime(2008, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Veljković", 92.94m },
                    { 179, null, new DateTime(2003, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Stefanović", 81.32m },
                    { 180, null, new DateTime(2007, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Bojanić", 114.29m },
                    { 181, null, new DateTime(1992, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Petrović", 86.87m },
                    { 182, null, new DateTime(2004, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Zoranović", 88.50m },
                    { 183, null, new DateTime(1996, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Petrović", 65.63m },
                    { 184, null, new DateTime(1993, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Nikolić", 114.17m },
                    { 185, null, new DateTime(2007, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Stefanović", 100.89m },
                    { 186, null, new DateTime(1997, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Šaš", 116.68m },
                    { 187, null, new DateTime(1994, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Veljković", 110.57m },
                    { 188, null, new DateTime(1994, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Milošević", 67.09m },
                    { 189, null, new DateTime(1993, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Bojanić", 107.88m },
                    { 190, null, new DateTime(1994, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Dragić", 95.78m },
                    { 191, null, new DateTime(1991, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Nikolić", 49.33m },
                    { 192, null, new DateTime(1992, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Ivanović", 100.10m },
                    { 193, null, new DateTime(2010, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Ivanović", 101.80m },
                    { 194, null, new DateTime(2009, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Petrović", 96.54m },
                    { 195, null, new DateTime(1990, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Slobodanović", 60.19m },
                    { 196, null, new DateTime(2002, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Aleksić", 48.50m },
                    { 197, null, new DateTime(1990, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Dragić", 117.46m },
                    { 198, null, new DateTime(1996, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Nikolić", 44.85m },
                    { 199, null, new DateTime(1992, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Ivanović", 77.70m },
                    { 200, null, new DateTime(2009, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Milošević", 98.45m },
                    { 201, null, new DateTime(2001, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Zoranović", 71.16m },
                    { 202, null, new DateTime(2010, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Nikolić", 73.45m },
                    { 203, null, new DateTime(2006, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Zoranović", 97.47m },
                    { 204, null, new DateTime(1996, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Bojanić", 51.04m },
                    { 205, null, new DateTime(2005, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Šaš", 116.29m },
                    { 206, null, new DateTime(2006, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Slobodanović", 99.13m },
                    { 207, null, new DateTime(2001, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Anić", 40.85m },
                    { 208, null, new DateTime(1997, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Aleksić", 46.25m },
                    { 209, null, new DateTime(2010, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Bojanić", 57.57m },
                    { 210, null, new DateTime(1994, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Radovanović", 47.73m },
                    { 211, null, new DateTime(1993, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Bojanić", 114.40m },
                    { 212, null, new DateTime(1993, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Dragić", 71.79m },
                    { 213, null, new DateTime(1997, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Anić", 47.72m },
                    { 214, null, new DateTime(2004, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Ivanović", 100.63m },
                    { 215, null, new DateTime(1992, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Petrović", 64.84m },
                    { 216, null, new DateTime(2010, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Aleksić", 88.19m },
                    { 217, null, new DateTime(1998, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Petrović", 62.44m },
                    { 218, null, new DateTime(1999, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Milošević", 51.76m },
                    { 219, null, new DateTime(2002, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Zoranović", 43.24m },
                    { 220, null, new DateTime(1993, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Slobodanović", 84.84m },
                    { 221, null, new DateTime(2004, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Milošević", 49.78m },
                    { 222, null, new DateTime(2002, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Radovanović", 94.84m },
                    { 223, null, new DateTime(2010, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Stefanović", 115.81m },
                    { 224, null, new DateTime(2002, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Ivanović", 52.48m },
                    { 225, null, new DateTime(2010, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Aleksić", 67.07m },
                    { 226, null, new DateTime(2002, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Aleksić", 67.20m },
                    { 227, null, new DateTime(2001, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Bojanić", 62.12m },
                    { 228, null, new DateTime(2006, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Slobodanović", 59.71m },
                    { 229, null, new DateTime(2002, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Zoranović", 74.77m },
                    { 230, null, new DateTime(2003, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Slobodanović", 91.37m },
                    { 231, null, new DateTime(2008, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Petrović", 55.42m },
                    { 232, null, new DateTime(1999, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Dragić", 118.64m },
                    { 233, null, new DateTime(2002, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Veljković", 89.39m },
                    { 234, null, new DateTime(1993, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Zoranović", 62.76m },
                    { 235, null, new DateTime(1997, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Anić", 117.44m },
                    { 236, null, new DateTime(2002, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Marković", 40.68m },
                    { 237, null, new DateTime(1996, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Stefanović", 69.10m },
                    { 238, null, new DateTime(2001, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Stefanović", 97.70m },
                    { 239, null, new DateTime(1992, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Slobodanović", 72.09m },
                    { 240, null, new DateTime(1992, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Veljković", 117.52m },
                    { 241, null, new DateTime(2000, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Petrović", 67.22m },
                    { 242, null, new DateTime(1995, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Radovanović", 62.53m },
                    { 243, null, new DateTime(2006, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Stefanović", 73.39m },
                    { 244, null, new DateTime(1994, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Ivanović", 41.39m },
                    { 245, null, new DateTime(1991, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Milošević", 61.55m },
                    { 246, null, new DateTime(1990, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Anić", 114.69m },
                    { 247, null, new DateTime(2004, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Šaš", 67.58m },
                    { 248, null, new DateTime(1994, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Slobodanović", 95.00m },
                    { 249, null, new DateTime(2002, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Milošević", 67.25m },
                    { 250, null, new DateTime(1995, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Marković", 61.76m },
                    { 251, null, new DateTime(2009, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Marković", 80.64m },
                    { 252, null, new DateTime(1990, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Milošević", 114.48m },
                    { 253, null, new DateTime(2005, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Marković", 113.87m },
                    { 254, null, new DateTime(2000, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Stefanović", 73.24m },
                    { 255, null, new DateTime(2000, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Zoranović", 113.80m },
                    { 256, null, new DateTime(2001, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Milošević", 42.92m },
                    { 257, null, new DateTime(2004, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Radovanović", 103.32m },
                    { 258, null, new DateTime(2006, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Radovanović", 74.51m },
                    { 259, null, new DateTime(1992, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Petrović", 49.37m },
                    { 260, null, new DateTime(1995, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Bojanić", 65.48m },
                    { 261, null, new DateTime(1994, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Dragić", 104.59m },
                    { 262, null, new DateTime(2006, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Anić", 66.19m },
                    { 263, null, new DateTime(1990, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Petrović", 40.54m },
                    { 264, null, new DateTime(2003, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Slobodanović", 109.62m },
                    { 265, null, new DateTime(2004, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Nikolić", 83.05m },
                    { 266, null, new DateTime(1995, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Marković", 74.48m },
                    { 267, null, new DateTime(2002, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Petrović", 107.80m },
                    { 268, null, new DateTime(2006, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Veljković", 89.56m },
                    { 269, null, new DateTime(1991, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Milošević", 79.11m },
                    { 270, null, new DateTime(2003, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Šaš", 97.82m },
                    { 271, null, new DateTime(1996, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Ivanović", 52.61m },
                    { 272, null, new DateTime(1995, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Aleksić", 98.41m },
                    { 273, null, new DateTime(2000, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Šaš", 43.55m },
                    { 274, null, new DateTime(2003, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Zoranović", 84.12m },
                    { 275, null, new DateTime(2003, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Radovanović", 105.70m },
                    { 276, null, new DateTime(1996, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Anić", 46.45m },
                    { 277, null, new DateTime(1992, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Zoranović", 94.27m },
                    { 278, null, new DateTime(2010, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Nikolić", 52.10m },
                    { 279, null, new DateTime(1995, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Marković", 102.67m },
                    { 280, null, new DateTime(1998, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Dragić", 101.06m },
                    { 281, null, new DateTime(2001, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Petrović", 67.40m },
                    { 282, null, new DateTime(1991, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Ivanović", 82.89m },
                    { 283, null, new DateTime(1995, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Veljković", 117.45m },
                    { 284, null, new DateTime(1996, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Šaš", 116.15m },
                    { 285, null, new DateTime(2004, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Zoranović", 59.86m },
                    { 286, null, new DateTime(2005, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Slobodanović", 52.07m },
                    { 287, null, new DateTime(1996, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Aleksić", 51.05m },
                    { 288, null, new DateTime(2000, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Radovanović", 81.25m },
                    { 289, null, new DateTime(2004, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Šaš", 45.65m },
                    { 290, null, new DateTime(2001, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Dragić", 102.54m },
                    { 291, null, new DateTime(2009, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Aleksić", 102.78m },
                    { 292, null, new DateTime(1998, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Radovanović", 117.96m },
                    { 293, null, new DateTime(1998, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Nikolić", 56.86m },
                    { 294, null, new DateTime(2006, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Anić", 110.66m },
                    { 295, null, new DateTime(2001, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Nikolić", 88.30m },
                    { 296, null, new DateTime(2004, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Aleksić", 119.60m },
                    { 297, null, new DateTime(2002, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Zoranović", 97.42m },
                    { 298, null, new DateTime(1990, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Zoranović", 61.60m },
                    { 299, null, new DateTime(1993, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Dragić", 74.28m },
                    { 300, null, new DateTime(2009, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Stefanović", 86.91m },
                    { 301, null, new DateTime(1992, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Nikolić", 94.16m },
                    { 302, null, new DateTime(1999, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Anić", 59.12m },
                    { 303, null, new DateTime(2002, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Radovanović", 68.48m },
                    { 304, null, new DateTime(1999, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Aleksić", 101.05m },
                    { 305, null, new DateTime(2007, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Aleksić", 44.81m },
                    { 306, null, new DateTime(2003, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Radovanović", 41.67m },
                    { 307, null, new DateTime(2002, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Bojanić", 83.88m },
                    { 308, null, new DateTime(1998, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Dragić", 90.76m },
                    { 309, null, new DateTime(2006, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Ivanović", 61.70m },
                    { 310, null, new DateTime(2001, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Nikolić", 50.71m },
                    { 311, null, new DateTime(2005, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Radovanović", 119.69m },
                    { 312, null, new DateTime(2000, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Anić", 43.88m },
                    { 313, null, new DateTime(2001, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Zoranović", 74.05m },
                    { 314, null, new DateTime(2009, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Nikolić", 43.43m },
                    { 315, null, new DateTime(2007, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Stefanović", 113.80m },
                    { 316, null, new DateTime(2005, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Veljković", 112.50m },
                    { 317, null, new DateTime(2009, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Dragić", 101.87m },
                    { 318, null, new DateTime(1990, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Anić", 58.50m },
                    { 319, null, new DateTime(1994, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Marković", 84.58m },
                    { 320, null, new DateTime(1994, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Veljković", 109.75m },
                    { 321, null, new DateTime(1990, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Radovanović", 116.62m },
                    { 322, null, new DateTime(2010, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Zoranović", 54.63m },
                    { 323, null, new DateTime(1991, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Ivanović", 46.74m },
                    { 324, null, new DateTime(2005, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Slobodanović", 109.68m },
                    { 325, null, new DateTime(1998, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Veljković", 63.53m },
                    { 326, null, new DateTime(2000, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Bojanić", 99.44m },
                    { 327, null, new DateTime(1994, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Radovanović", 111.64m },
                    { 328, null, new DateTime(1993, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Aleksić", 74.21m },
                    { 329, null, new DateTime(1992, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Veljković", 116.75m },
                    { 330, null, new DateTime(1995, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Ivanović", 43.77m },
                    { 331, null, new DateTime(2003, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Marković", 99.32m },
                    { 332, null, new DateTime(1998, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Šaš", 64.92m },
                    { 333, null, new DateTime(2007, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Milošević", 45.52m },
                    { 334, null, new DateTime(2004, 8, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Šaš", 72.08m },
                    { 335, null, new DateTime(2004, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Ivanović", 57.11m },
                    { 336, null, new DateTime(2009, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Slobodanović", 116.75m },
                    { 337, null, new DateTime(1996, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Stefanović", 43.75m },
                    { 338, null, new DateTime(1997, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Marković", 51.71m },
                    { 339, null, new DateTime(1995, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Aleksić", 61.97m },
                    { 340, null, new DateTime(1991, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Stefanović", 46.96m },
                    { 341, null, new DateTime(2002, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Anić", 100.38m },
                    { 342, null, new DateTime(2006, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Anić", 114.20m },
                    { 343, null, new DateTime(2005, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Slobodanović", 94.01m },
                    { 344, null, new DateTime(1995, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Milošević", 88.16m },
                    { 345, null, new DateTime(2000, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Petrović", 51.47m },
                    { 346, null, new DateTime(2003, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Milošević", 74.87m },
                    { 347, null, new DateTime(1995, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Šaš", 105.29m },
                    { 348, null, new DateTime(1997, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Dragić", 96.92m },
                    { 349, null, new DateTime(2001, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Šaš", 53.86m },
                    { 350, null, new DateTime(1997, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Zoranović", 92.97m },
                    { 351, null, new DateTime(2004, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Šaš", 113.20m },
                    { 352, null, new DateTime(1993, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Petrović", 98.54m },
                    { 353, null, new DateTime(2008, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Nikolić", 73.73m },
                    { 354, null, new DateTime(2002, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, "Veljković", 43.27m },
                    { 355, null, new DateTime(1991, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Veljković", 119.15m },
                    { 356, null, new DateTime(2000, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Slobodanović", 97.32m },
                    { 357, null, new DateTime(1998, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Aleksić", 59.58m },
                    { 358, null, new DateTime(2004, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Veljković", 81.76m },
                    { 359, null, new DateTime(1992, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Radovanović", 45.29m },
                    { 360, null, new DateTime(1993, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Slobodanović", 89.01m },
                    { 361, null, new DateTime(1999, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Nikolić", 43.43m },
                    { 362, null, new DateTime(2004, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Veljković", 62.31m },
                    { 363, null, new DateTime(1993, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Zoranović", 99.40m },
                    { 364, null, new DateTime(2002, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Anić", 56.04m },
                    { 365, null, new DateTime(2004, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Bojanić", 103.77m },
                    { 366, null, new DateTime(2010, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Slobodanović", 58.70m },
                    { 367, null, new DateTime(1993, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Petrović", 62.22m },
                    { 368, null, new DateTime(2003, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Milošević", 65.85m },
                    { 369, null, new DateTime(2009, 3, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Petrović", 64.16m },
                    { 370, null, new DateTime(2007, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Bojanić", 63.02m },
                    { 371, null, new DateTime(2006, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Ivanović", 61.75m },
                    { 372, null, new DateTime(2010, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Anić", 53.71m },
                    { 373, null, new DateTime(2001, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Aleksić", 100.50m },
                    { 374, null, new DateTime(2010, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, "Petrović", 103.63m },
                    { 375, null, new DateTime(2006, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Veljković", 89.87m },
                    { 376, null, new DateTime(2005, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Radovanović", 70.78m },
                    { 377, null, new DateTime(2003, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 0, "Zoranović", 81.74m },
                    { 378, null, new DateTime(1997, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Radovanović", 63.20m },
                    { 379, null, new DateTime(2003, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Veljković", 55.78m },
                    { 380, null, new DateTime(1991, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 0, "Šaš", 53.34m },
                    { 381, null, new DateTime(1995, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Petrović", 109.15m },
                    { 382, null, new DateTime(2005, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Stefanović", 46.96m },
                    { 383, null, new DateTime(2005, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 0, "Milošević", 71.10m },
                    { 384, null, new DateTime(1991, 7, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, "Petrović", 51.94m },
                    { 385, null, new DateTime(2006, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Milošević", 82.78m },
                    { 386, null, new DateTime(1991, 3, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Šaš", 118.82m },
                    { 387, null, new DateTime(2002, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 0, "Marković", 119.75m },
                    { 388, null, new DateTime(2010, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, "Bojanić", 69.49m },
                    { 389, null, new DateTime(1990, 6, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, "Nikolić", 85.00m },
                    { 390, null, new DateTime(1998, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Ivanović", 46.00m },
                    { 1001, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jovan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Marković", 65.00m },
                    { 1002, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Luka", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Anić", 65.00m },
                    { 1003, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nemanja", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Ivanović", 65.00m },
                    { 1004, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uroš", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Petrović", 65.00m },
                    { 1005, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vuk", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Stefanović", 65.00m },
                    { 1006, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Goran", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Aleksić", 65.00m },
                    { 1007, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Darko", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Nikolić", 65.00m },
                    { 1008, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Igor", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Dragić", 65.00m },
                    { 1009, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mladen", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Radovanović", 65.00m },
                    { 1010, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Branko", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Veljković", 65.00m },
                    { 1011, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Bojanić", 65.00m },
                    { 1012, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vojislav", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Slobodanović", 65.00m },
                    { 1013, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Srdjan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Zoranović", 65.00m },
                    { 1014, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mirko", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Šaš", 65.00m },
                    { 1015, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danilo", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Milošević", 65.00m },
                    { 1016, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radomir", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Marković", 65.00m },
                    { 1017, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Predrag", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Anić", 65.00m },
                    { 1018, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nebojša", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Ivanović", 65.00m },
                    { 1019, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorislav", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Petrović", 65.00m },
                    { 1020, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zdravko", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Stefanović", 65.00m },
                    { 1021, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slavko", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Aleksić", 65.00m },
                    { 1022, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đorđe", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Nikolić", 65.00m },
                    { 1023, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bogdan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Dragić", 65.00m },
                    { 1024, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milovan", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Radovanović", 65.00m },
                    { 1025, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Čedomir", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Veljković", 65.00m },
                    { 1026, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radoslav", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Bojanić", 65.00m },
                    { 1027, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Velimir", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Slobodanović", 65.00m },
                    { 1028, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tomislav", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Zoranović", 65.00m },
                    { 1029, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dobrivoje", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Šaš", 65.00m },
                    { 1030, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragoslav", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 0, "Milošević", 65.00m },
                    { 1031, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Maja", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Marković", 53.00m },
                    { 1032, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tamara", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Anić", 53.00m },
                    { 1033, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Snežana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Ivanović", 53.00m },
                    { 1034, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Biljana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Petrović", 53.00m },
                    { 1035, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gordana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Stefanović", 53.00m },
                    { 1036, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radmila", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Aleksić", 53.00m },
                    { 1037, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slavica", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Nikolić", 53.00m },
                    { 1038, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dijana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Dragić", 53.00m },
                    { 1039, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mirjana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Radovanović", 53.00m },
                    { 1040, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Branka", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Veljković", 53.00m },
                    { 1041, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Violeta", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Bojanić", 53.00m },
                    { 1042, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragica", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Slobodanović", 53.00m },
                    { 1043, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jasmina", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Zoranović", 53.00m },
                    { 1044, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ljiljana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Šaš", 53.00m },
                    { 1045, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Neda", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Milošević", 53.00m },
                    { 1046, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rada", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Marković", 53.00m },
                    { 1047, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Anić", 53.00m },
                    { 1048, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tijana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Ivanović", 53.00m },
                    { 1049, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Andrijana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Petrović", 53.00m },
                    { 1050, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Valerija", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Stefanović", 53.00m },
                    { 1051, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milena", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Aleksić", 53.00m },
                    { 1052, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Nikolić", 53.00m },
                    { 1053, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Olga", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Dragić", 53.00m },
                    { 1054, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Radovanović", 53.00m },
                    { 1055, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Veljković", 53.00m },
                    { 1056, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kristina", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Bojanić", 53.00m },
                    { 1057, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Emilija", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Slobodanović", 53.00m },
                    { 1058, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Zoranović", 53.00m },
                    { 1059, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sanja", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Šaš", 53.00m },
                    { 1060, null, new DateTime(2001, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nevena", 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, "Milošević", 53.00m }
                });

            migrationBuilder.InsertData(
                table: "TurnirTakmicari",
                columns: new[] { "Id", "TakmicarId", "TipPrijave", "TurnirId" },
                values: new object[,]
                {
                    { 1, 1, 0, 1 },
                    { 2, 2, 0, 1 },
                    { 3, 3, 0, 1 },
                    { 4, 4, 0, 1 },
                    { 5, 5, 0, 1 },
                    { 6, 6, 0, 1 },
                    { 7, 7, 0, 1 },
                    { 8, 8, 0, 1 },
                    { 9, 9, 0, 1 },
                    { 10, 10, 0, 1 },
                    { 11, 11, 0, 1 },
                    { 12, 12, 0, 1 },
                    { 13, 13, 0, 1 },
                    { 14, 14, 0, 1 },
                    { 15, 15, 0, 1 },
                    { 16, 16, 0, 1 },
                    { 17, 17, 0, 1 },
                    { 18, 18, 0, 1 },
                    { 19, 19, 0, 1 },
                    { 20, 20, 0, 1 },
                    { 21, 21, 0, 1 },
                    { 22, 22, 0, 1 },
                    { 23, 23, 0, 1 },
                    { 24, 24, 0, 1 },
                    { 25, 25, 0, 1 },
                    { 26, 26, 0, 1 },
                    { 27, 27, 0, 1 },
                    { 28, 28, 0, 1 },
                    { 29, 29, 0, 1 },
                    { 30, 30, 0, 1 },
                    { 31, 31, 0, 1 },
                    { 32, 32, 0, 1 },
                    { 33, 33, 0, 1 },
                    { 34, 34, 0, 1 },
                    { 35, 35, 0, 1 },
                    { 36, 36, 0, 1 },
                    { 37, 37, 0, 1 },
                    { 38, 38, 0, 1 },
                    { 39, 39, 0, 1 },
                    { 40, 40, 0, 1 },
                    { 41, 125, 0, 1 },
                    { 42, 126, 0, 1 },
                    { 43, 127, 0, 1 },
                    { 44, 128, 0, 1 },
                    { 45, 129, 0, 1 },
                    { 46, 130, 0, 1 },
                    { 47, 131, 0, 1 },
                    { 48, 132, 0, 1 },
                    { 49, 133, 0, 1 },
                    { 50, 134, 0, 1 },
                    { 51, 135, 0, 1 },
                    { 52, 136, 0, 1 },
                    { 53, 137, 0, 1 },
                    { 54, 138, 0, 1 },
                    { 55, 139, 0, 1 },
                    { 56, 140, 0, 1 },
                    { 57, 141, 0, 1 },
                    { 58, 142, 0, 1 },
                    { 59, 143, 0, 1 },
                    { 60, 144, 0, 1 },
                    { 61, 145, 0, 1 },
                    { 62, 146, 0, 1 },
                    { 63, 147, 0, 1 },
                    { 64, 148, 0, 1 },
                    { 65, 149, 0, 1 },
                    { 66, 150, 0, 1 },
                    { 67, 151, 0, 1 },
                    { 68, 152, 0, 1 },
                    { 69, 153, 0, 1 },
                    { 70, 154, 0, 1 },
                    { 71, 155, 0, 1 },
                    { 72, 156, 0, 1 },
                    { 73, 157, 0, 1 },
                    { 74, 158, 0, 1 },
                    { 75, 159, 0, 1 },
                    { 76, 160, 0, 1 },
                    { 77, 161, 0, 1 },
                    { 78, 162, 0, 1 },
                    { 79, 163, 0, 1 },
                    { 80, 164, 0, 1 },
                    { 81, 165, 0, 1 },
                    { 82, 166, 0, 1 },
                    { 83, 167, 0, 1 },
                    { 84, 168, 0, 1 },
                    { 85, 169, 0, 1 },
                    { 86, 170, 0, 1 },
                    { 87, 171, 0, 1 },
                    { 88, 172, 0, 1 },
                    { 89, 173, 0, 1 },
                    { 90, 223, 0, 1 },
                    { 91, 224, 0, 1 },
                    { 92, 225, 0, 1 },
                    { 93, 226, 0, 1 },
                    { 94, 227, 0, 1 },
                    { 95, 228, 0, 1 },
                    { 96, 229, 0, 1 },
                    { 97, 230, 0, 1 },
                    { 98, 231, 0, 1 },
                    { 99, 232, 0, 1 },
                    { 100, 233, 0, 1 },
                    { 101, 234, 0, 1 },
                    { 102, 235, 0, 1 },
                    { 103, 236, 0, 1 },
                    { 104, 237, 0, 1 },
                    { 105, 238, 0, 1 },
                    { 106, 239, 0, 1 },
                    { 107, 240, 0, 1 },
                    { 108, 241, 0, 1 },
                    { 109, 242, 0, 1 },
                    { 110, 243, 0, 1 },
                    { 111, 244, 0, 1 },
                    { 112, 245, 0, 1 },
                    { 113, 246, 0, 1 },
                    { 114, 247, 0, 1 },
                    { 115, 248, 0, 1 },
                    { 116, 249, 0, 1 },
                    { 117, 250, 0, 1 },
                    { 118, 251, 0, 1 },
                    { 119, 252, 0, 1 },
                    { 120, 253, 0, 1 },
                    { 121, 254, 0, 1 },
                    { 122, 255, 0, 1 },
                    { 123, 256, 0, 1 },
                    { 124, 257, 0, 1 },
                    { 125, 258, 0, 1 },
                    { 126, 259, 0, 1 },
                    { 127, 260, 0, 1 },
                    { 128, 261, 0, 1 },
                    { 129, 262, 0, 1 },
                    { 130, 263, 0, 1 },
                    { 131, 264, 0, 1 },
                    { 132, 265, 0, 1 },
                    { 133, 266, 0, 1 },
                    { 134, 41, 2, 2 },
                    { 135, 42, 2, 2 },
                    { 136, 43, 2, 2 },
                    { 137, 44, 2, 2 },
                    { 138, 45, 2, 2 },
                    { 139, 46, 2, 2 },
                    { 140, 47, 2, 2 },
                    { 141, 48, 2, 2 },
                    { 142, 49, 2, 2 },
                    { 143, 50, 2, 2 },
                    { 144, 51, 2, 2 },
                    { 145, 52, 2, 2 },
                    { 146, 53, 2, 2 },
                    { 147, 54, 2, 2 },
                    { 148, 55, 2, 2 },
                    { 149, 56, 2, 2 },
                    { 150, 57, 2, 2 },
                    { 151, 58, 2, 2 },
                    { 152, 59, 2, 2 },
                    { 153, 60, 2, 2 },
                    { 154, 61, 2, 2 },
                    { 155, 62, 2, 2 },
                    { 156, 63, 2, 2 },
                    { 157, 64, 2, 2 },
                    { 158, 65, 2, 2 },
                    { 159, 66, 2, 2 },
                    { 160, 67, 2, 2 },
                    { 161, 68, 2, 2 },
                    { 162, 69, 2, 2 },
                    { 163, 70, 2, 2 },
                    { 164, 71, 2, 2 },
                    { 165, 72, 2, 2 },
                    { 166, 73, 2, 2 },
                    { 167, 74, 2, 2 },
                    { 168, 75, 2, 2 },
                    { 169, 76, 2, 2 },
                    { 170, 77, 2, 2 },
                    { 171, 78, 2, 2 },
                    { 172, 79, 2, 2 },
                    { 173, 80, 2, 2 },
                    { 174, 81, 2, 2 },
                    { 175, 82, 2, 2 },
                    { 176, 83, 2, 2 },
                    { 177, 84, 2, 2 },
                    { 178, 85, 2, 2 },
                    { 179, 86, 2, 2 },
                    { 180, 87, 2, 2 },
                    { 181, 88, 2, 2 },
                    { 182, 89, 2, 2 },
                    { 183, 90, 2, 2 },
                    { 184, 91, 2, 2 },
                    { 185, 92, 2, 2 },
                    { 186, 93, 2, 2 },
                    { 187, 94, 2, 2 },
                    { 188, 95, 2, 2 },
                    { 189, 96, 2, 2 },
                    { 190, 97, 2, 2 },
                    { 191, 98, 2, 2 },
                    { 192, 99, 2, 2 },
                    { 193, 100, 2, 2 },
                    { 194, 101, 2, 2 },
                    { 195, 102, 2, 2 },
                    { 196, 103, 2, 2 },
                    { 197, 104, 2, 2 },
                    { 198, 105, 2, 2 },
                    { 199, 106, 2, 2 },
                    { 200, 107, 2, 2 },
                    { 201, 108, 2, 2 },
                    { 202, 109, 2, 2 },
                    { 203, 110, 2, 2 },
                    { 204, 111, 2, 2 },
                    { 205, 112, 2, 2 },
                    { 206, 113, 2, 2 },
                    { 207, 114, 2, 2 },
                    { 208, 115, 2, 2 },
                    { 209, 116, 2, 2 },
                    { 210, 117, 2, 2 },
                    { 211, 118, 2, 2 },
                    { 212, 119, 2, 2 },
                    { 213, 120, 2, 2 },
                    { 214, 121, 2, 2 },
                    { 215, 122, 2, 2 },
                    { 216, 123, 2, 2 },
                    { 217, 124, 2, 2 },
                    { 218, 267, 2, 2 },
                    { 219, 268, 2, 2 },
                    { 220, 269, 2, 2 },
                    { 221, 270, 2, 2 },
                    { 222, 271, 2, 2 },
                    { 223, 272, 2, 2 },
                    { 224, 273, 2, 2 },
                    { 225, 274, 2, 2 },
                    { 226, 275, 2, 2 },
                    { 227, 276, 2, 2 },
                    { 228, 277, 2, 2 },
                    { 229, 278, 2, 2 },
                    { 230, 279, 2, 2 },
                    { 231, 280, 2, 2 },
                    { 232, 281, 2, 2 },
                    { 233, 282, 2, 2 },
                    { 234, 283, 2, 2 },
                    { 235, 284, 2, 2 },
                    { 236, 285, 2, 2 },
                    { 237, 286, 2, 2 },
                    { 238, 287, 2, 2 },
                    { 239, 288, 2, 2 },
                    { 240, 289, 2, 2 },
                    { 241, 290, 2, 2 },
                    { 242, 291, 2, 2 },
                    { 243, 292, 2, 2 },
                    { 244, 293, 2, 2 },
                    { 245, 294, 2, 2 },
                    { 246, 295, 2, 2 },
                    { 247, 296, 2, 2 },
                    { 248, 297, 2, 2 },
                    { 249, 298, 2, 2 },
                    { 250, 299, 2, 2 },
                    { 251, 300, 2, 2 },
                    { 252, 301, 2, 2 },
                    { 253, 302, 2, 2 },
                    { 254, 303, 2, 2 },
                    { 255, 304, 2, 2 },
                    { 256, 305, 2, 2 },
                    { 257, 306, 2, 2 },
                    { 258, 307, 2, 2 },
                    { 259, 308, 2, 2 },
                    { 260, 309, 2, 2 },
                    { 261, 310, 2, 2 },
                    { 262, 1001, 1, 3 },
                    { 263, 1001, 0, 3 },
                    { 264, 1002, 1, 3 },
                    { 265, 1002, 0, 3 },
                    { 266, 1003, 1, 3 },
                    { 267, 1003, 0, 3 },
                    { 268, 1004, 1, 3 },
                    { 269, 1004, 0, 3 },
                    { 270, 1005, 1, 3 },
                    { 271, 1005, 0, 3 },
                    { 272, 1006, 1, 3 },
                    { 273, 1006, 0, 3 },
                    { 274, 1007, 1, 3 },
                    { 275, 1007, 0, 3 },
                    { 276, 1008, 1, 3 },
                    { 277, 1008, 0, 3 },
                    { 278, 1009, 1, 3 },
                    { 279, 1009, 0, 3 },
                    { 280, 1010, 1, 3 },
                    { 281, 1010, 0, 3 },
                    { 282, 1011, 1, 3 },
                    { 283, 1011, 0, 3 },
                    { 284, 1012, 1, 3 },
                    { 285, 1012, 0, 3 },
                    { 286, 1013, 1, 3 },
                    { 287, 1013, 0, 3 },
                    { 288, 1014, 1, 3 },
                    { 289, 1014, 0, 3 },
                    { 290, 1015, 1, 3 },
                    { 291, 1015, 0, 3 },
                    { 292, 1016, 1, 3 },
                    { 293, 1016, 0, 3 },
                    { 294, 1017, 1, 3 },
                    { 295, 1017, 0, 3 },
                    { 296, 1018, 1, 3 },
                    { 297, 1018, 0, 3 },
                    { 298, 1019, 1, 3 },
                    { 299, 1019, 0, 3 },
                    { 300, 1020, 1, 3 },
                    { 301, 1020, 0, 3 },
                    { 302, 1021, 1, 3 },
                    { 303, 1021, 0, 3 },
                    { 304, 1022, 1, 3 },
                    { 305, 1022, 0, 3 },
                    { 306, 1023, 1, 3 },
                    { 307, 1023, 0, 3 },
                    { 308, 1024, 1, 3 },
                    { 309, 1024, 0, 3 },
                    { 310, 1025, 1, 3 },
                    { 311, 1025, 0, 3 },
                    { 312, 1026, 1, 3 },
                    { 313, 1026, 0, 3 },
                    { 314, 1027, 1, 3 },
                    { 315, 1027, 0, 3 },
                    { 316, 1028, 1, 3 },
                    { 317, 1028, 0, 3 },
                    { 318, 1029, 1, 3 },
                    { 319, 1029, 0, 3 },
                    { 320, 1030, 1, 3 },
                    { 321, 1030, 0, 3 },
                    { 322, 1031, 1, 3 },
                    { 323, 1031, 0, 3 },
                    { 324, 1032, 1, 3 },
                    { 325, 1032, 0, 3 },
                    { 326, 1033, 1, 3 },
                    { 327, 1033, 0, 3 },
                    { 328, 1034, 1, 3 },
                    { 329, 1034, 0, 3 },
                    { 330, 1035, 1, 3 },
                    { 331, 1035, 0, 3 },
                    { 332, 1036, 1, 3 },
                    { 333, 1036, 0, 3 },
                    { 334, 1037, 1, 3 },
                    { 335, 1037, 0, 3 },
                    { 336, 1038, 1, 3 },
                    { 337, 1038, 0, 3 },
                    { 338, 1039, 1, 3 },
                    { 339, 1039, 0, 3 },
                    { 340, 1040, 1, 3 },
                    { 341, 1040, 0, 3 },
                    { 342, 1041, 1, 3 },
                    { 343, 1041, 0, 3 },
                    { 344, 1042, 1, 3 },
                    { 345, 1042, 0, 3 },
                    { 346, 1043, 1, 3 },
                    { 347, 1043, 0, 3 },
                    { 348, 1044, 1, 3 },
                    { 349, 1044, 0, 3 },
                    { 350, 1045, 1, 3 },
                    { 351, 1045, 0, 3 },
                    { 352, 1046, 1, 3 },
                    { 353, 1046, 0, 3 },
                    { 354, 1047, 1, 3 },
                    { 355, 1047, 0, 3 },
                    { 356, 1048, 1, 3 },
                    { 357, 1048, 0, 3 },
                    { 358, 1049, 1, 3 },
                    { 359, 1049, 0, 3 },
                    { 360, 1050, 1, 3 },
                    { 361, 1050, 0, 3 },
                    { 362, 1051, 1, 3 },
                    { 363, 1051, 0, 3 },
                    { 364, 1052, 1, 3 },
                    { 365, 1052, 0, 3 },
                    { 366, 1053, 1, 3 },
                    { 367, 1053, 0, 3 },
                    { 368, 1054, 1, 3 },
                    { 369, 1054, 0, 3 },
                    { 370, 1055, 1, 3 },
                    { 371, 1055, 0, 3 },
                    { 372, 1056, 1, 3 },
                    { 373, 1056, 0, 3 },
                    { 374, 1057, 1, 3 },
                    { 375, 1057, 0, 3 },
                    { 376, 1058, 1, 3 },
                    { 377, 1058, 0, 3 },
                    { 378, 1059, 1, 3 },
                    { 379, 1059, 0, 3 },
                    { 380, 1060, 1, 3 },
                    { 381, 1060, 0, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_EkipaTakmicari_EkipaId_TakmicarId",
                table: "EkipaTakmicari",
                columns: new[] { "EkipaId", "TakmicarId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EkipaTakmicari_TakmicarId",
                table: "EkipaTakmicari",
                column: "TakmicarId");

            migrationBuilder.CreateIndex(
                name: "IX_Ekipe_KlubId",
                table: "Ekipe",
                column: "KlubId");

            migrationBuilder.CreateIndex(
                name: "IX_Ekipe_TurnirId",
                table: "Ekipe",
                column: "TurnirId");

            migrationBuilder.CreateIndex(
                name: "IX_Ekipe_UzrasnaKategorijaId",
                table: "Ekipe",
                column: "UzrasnaKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_KataKategorijaKlase_KataKategorijaId",
                table: "KataKategorijaKlase",
                column: "KataKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_KataKategorije_SezonaId",
                table: "KataKategorije",
                column: "SezonaId");

            migrationBuilder.CreateIndex(
                name: "IX_KataKategorije_UzrasnaKategorijaId",
                table: "KataKategorije",
                column: "UzrasnaKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_Korisnici_KlubId",
                table: "Korisnici",
                column: "KlubId");

            migrationBuilder.CreateIndex(
                name: "IX_Korisnici_KorisnikIme",
                table: "Korisnici",
                column: "KorisnikIme",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeceviZrebanja_PobednikId",
                table: "MeceviZrebanja",
                column: "PobednikId");

            migrationBuilder.CreateIndex(
                name: "IX_MeceviZrebanja_Takmicar1Id",
                table: "MeceviZrebanja",
                column: "Takmicar1Id");

            migrationBuilder.CreateIndex(
                name: "IX_MeceviZrebanja_Takmicar2Id",
                table: "MeceviZrebanja",
                column: "Takmicar2Id");

            migrationBuilder.CreateIndex(
                name: "IX_MeceviZrebanja_ZrebKategorijaId",
                table: "MeceviZrebanja",
                column: "ZrebKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_PrijaveZrebanja_TakmicarId",
                table: "PrijaveZrebanja",
                column: "TakmicarId");

            migrationBuilder.CreateIndex(
                name: "IX_PrijaveZrebanja_ZrebKategorijaId",
                table: "PrijaveZrebanja",
                column: "ZrebKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_Takmicari_KlubId",
                table: "Takmicari",
                column: "KlubId");

            migrationBuilder.CreateIndex(
                name: "IX_TezinskeKategorije_SezonaId",
                table: "TezinskeKategorije",
                column: "SezonaId");

            migrationBuilder.CreateIndex(
                name: "IX_TezinskeKategorije_UzrasnaKategorijaId",
                table: "TezinskeKategorije",
                column: "UzrasnaKategorijaId");

            migrationBuilder.CreateIndex(
                name: "IX_Turniri_KlubId",
                table: "Turniri",
                column: "KlubId");

            migrationBuilder.CreateIndex(
                name: "IX_Turniri_SezonaId",
                table: "Turniri",
                column: "SezonaId");

            migrationBuilder.CreateIndex(
                name: "IX_TurnirOrganizatori_KorisnikId",
                table: "TurnirOrganizatori",
                column: "KorisnikId");

            migrationBuilder.CreateIndex(
                name: "IX_TurnirOrganizatori_TurnirId_KorisnikId",
                table: "TurnirOrganizatori",
                columns: new[] { "TurnirId", "KorisnikId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TurnirTakmicari_TakmicarId",
                table: "TurnirTakmicari",
                column: "TakmicarId");

            migrationBuilder.CreateIndex(
                name: "IX_TurnirTakmicari_TurnirId",
                table: "TurnirTakmicari",
                column: "TurnirId");

            migrationBuilder.CreateIndex(
                name: "IX_UzrasneKategorije_SezonaId",
                table: "UzrasneKategorije",
                column: "SezonaId");

            migrationBuilder.CreateIndex(
                name: "IX_UzrasneKategorije_TemplateId",
                table: "UzrasneKategorije",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_UzrasneKategorijeTemplate_Naziv_Disciplina",
                table: "UzrasneKategorijeTemplate",
                columns: new[] { "Naziv", "Disciplina" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Zreb_TurnirId",
                table: "Zreb",
                column: "TurnirId");

            migrationBuilder.CreateIndex(
                name: "IX_ZrebKategorija_ZrebId",
                table: "ZrebKategorija",
                column: "ZrebId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EkipaTakmicari");

            migrationBuilder.DropTable(
                name: "KataKategorijaKlase");

            migrationBuilder.DropTable(
                name: "MeceviZrebanja");

            migrationBuilder.DropTable(
                name: "TezinskeKategorije");

            migrationBuilder.DropTable(
                name: "TurnirOrganizatori");

            migrationBuilder.DropTable(
                name: "TurnirTakmicari");

            migrationBuilder.DropTable(
                name: "Ekipe");

            migrationBuilder.DropTable(
                name: "KataKategorije");

            migrationBuilder.DropTable(
                name: "PrijaveZrebanja");

            migrationBuilder.DropTable(
                name: "Korisnici");

            migrationBuilder.DropTable(
                name: "UzrasneKategorije");

            migrationBuilder.DropTable(
                name: "Takmicari");

            migrationBuilder.DropTable(
                name: "ZrebKategorija");

            migrationBuilder.DropTable(
                name: "UzrasneKategorijeTemplate");

            migrationBuilder.DropTable(
                name: "Zreb");

            migrationBuilder.DropTable(
                name: "Turniri");

            migrationBuilder.DropTable(
                name: "Klubovi");

            migrationBuilder.DropTable(
                name: "Sezone");
        }
    }
}
