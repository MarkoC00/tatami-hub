using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Diplomski.Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Klubovi",
                columns: new[] { "Id", "Adresa", "BrojTelefona", "Drzava", "Email", "Grad", "Naziv", "PostanskiBroj", "Trener" },
                values: new object[,]
                {
                    { 1, "Bul. Milutina Milankovića 18", "+381 11 123-4567", "Srbija", "info@judoklubbeograda.rs", "Beograd", "Judo Klub Beograda", 11000, "Marko Marković" },
                    { 2, "Gospodska 15", "+381 21 456-7890", "Srbija", "kontakt@karatevojin.rs", "Novi Sad", "Karate Klub Vojin", 21000, "Ana Anić" },
                    { 3, "Oktobarskog ustanka 25", "+381 18 789-0123", "Srbija", "info@taekwondoenergija.rs", "Niš", "Taekwondo Klub Energija", 18000, "Ivan Ivanović" },
                    { 4, "Cara Dušana 45", "+381 11 234-5678", "Srbija", "academy@bjj-beograd.rs", "Beograd", "BJJ Academy Beograd", 11000, "Petar Petrović" },
                    { 5, "Svetog Save 30", "+381 34 345-6789", "Srbija", "contact@kickboxing-thunder.rs", "Kragujevac", "Kickboxing Club Thunder", 34000, "Stefan Stefanović" },
                    { 6, "Moše Pijade 12", "+381 32 456-7890", "Srbija", "borci@kempo-cacak.rs", "Čačak", "Kempo Klub Borci", 32000, "Miroslav Mirić" },
                    { 7, "Bul. revolucije 78", "+381 11 567-8901", "Srbija", "sambo@sambo-bg.rs", "Beograd", "Sambo Klub Beograd", 11000, "Aleksandar Aleksić" },
                    { 8, "Nemanjina 88", "+381 11 678-9012", "Srbija", "info@usuklub.rs", "Beograd", "Ušu Klub Beograd", 11000, "Dragan Dragić" },
                    { 9, "Cara Hadžibulata 55", "+381 11 789-0123", "Srbija", "warriors@mmaacademy.rs", "Zemun", "MMA Academy Warriors", 11080, "Filip Filipović" },
                    { 10, "Korzo 20", "+381 24 890-1234", "Srbija", "zmaj@wushu-subotica.rs", "Subotica", "Wushu Klub Zmaj", 24000, "Vladimir Vladimirović" }
                });

            migrationBuilder.InsertData(
                table: "Turniri",
                columns: new[] { "Id", "Adresa", "DatumOdrzavanja", "DatumPocetkaPrijave", "DatumZavrsetkaPrijave", "Drzava", "DuzinaTrajanja", "Email", "Grad", "KlubId", "KontaktTelefon", "Kontenzacija", "MestoOdrzavanja", "Naziv", "Opis", "Organizator", "OrganizatorKlub", "TipPrijave" },
                values: new object[,]
                {
                    { 1, "Stadion Partizana", new DateTime(2026, 7, 11, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 4, 27, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Local), "Srbija", 3, "svetsko2026@judosrb.rs", "Beograd", null, "+381 11 100-0001", 500, "Hala Pionir", "Svetsko Prvenstvo Judo 2026", "Međunarodno svetsko takmičenje iz judoa za sve kategorije", "Judo Savez Srbije", "Judo Klub Beograda", 0 },
                    { 2, "Arena Štark", new DateTime(2026, 7, 16, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 5, 7, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Local), "Srbija", 2, "balkan2026@karate.rs", "Novi Sad", null, "+381 21 200-0002", 300, "Dvorana Arena Štark", "Balkansko Karate Prvenstvo 2026", "Takmičenje karate sportista sa Balkana, sve kategorije", "Karate Savez Balkana", "Karate Klub Vojin", 2 }
                });

            migrationBuilder.InsertData(
                table: "Takmicari",
                columns: new[] { "Id", "DatumRodjenja", "Ime", "KlubId", "Pojas", "Pol", "Prezime", "Tezina" },
                values: new object[,]
                {
                    { 1, new DateTime(1993, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 1, 5, 0, "Dragić", 61.0074140229297m },
                    { 2, new DateTime(1994, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 1, 4, 1, "Slobodanović", 60.5857118314997m },
                    { 3, new DateTime(2000, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 1, 6, 0, "Petrović", 42.8255053995296m },
                    { 4, new DateTime(1991, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 1, 6, 1, "Ivanović", 96.4121704066229m },
                    { 5, new DateTime(1993, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 1, 5, 1, "Bojanić", 112.497020770096m },
                    { 6, new DateTime(1996, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 1, 6, 1, "Marković", 86.6528229260132m },
                    { 7, new DateTime(2005, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 1, 1, 0, "Zoranović", 70.7658953362917m },
                    { 8, new DateTime(2003, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 1, 1, 0, "Slobodanović", 49.2141097081891m },
                    { 9, new DateTime(1993, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 1, 4, 1, "Veljković", 43.559868560899m },
                    { 10, new DateTime(2004, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 1, 1, 1, "Nikolić", 90.2770913626426m },
                    { 11, new DateTime(1991, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 1, 0, 0, "Stefanović", 97.4539795412933m },
                    { 12, new DateTime(1999, 3, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 1, 3, 0, "Slobodanović", 81.0796991181931m },
                    { 13, new DateTime(1990, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 1, 5, 0, "Marković", 45.1018476882492m },
                    { 14, new DateTime(1999, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 1, 4, 0, "Šaš", 70.0266353553285m },
                    { 15, new DateTime(1999, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 1, 4, 0, "Ivanović", 103.382902174901m },
                    { 16, new DateTime(2002, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 1, 0, 0, "Šaš", 98.8084121694828m },
                    { 17, new DateTime(2004, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 1, 0, 1, "Stefanović", 52.9890244887159m },
                    { 18, new DateTime(1993, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 1, 1, 0, "Slobodanović", 50.7754860496034m },
                    { 19, new DateTime(2006, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 1, 5, 1, "Milošević", 93.7634634476916m },
                    { 20, new DateTime(2003, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 1, 2, 0, "Milošević", 41.9373616212687m },
                    { 21, new DateTime(1995, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 1, 1, 1, "Petrović", 43.0784392371208m },
                    { 22, new DateTime(2010, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 1, 0, 1, "Anić", 49.7114678144974m },
                    { 23, new DateTime(2007, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 1, 0, 0, "Slobodanović", 40.7233808192999m },
                    { 24, new DateTime(2009, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 1, 2, 1, "Petrović", 107.623057657677m },
                    { 25, new DateTime(1994, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 1, 1, 1, "Veljković", 63.781132709133m },
                    { 26, new DateTime(2010, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 1, 1, 0, "Milošević", 102.530970602544m },
                    { 27, new DateTime(2001, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 1, 5, 1, "Stefanović", 84.4968554212231m },
                    { 28, new DateTime(2008, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 1, 2, 0, "Aleksić", 75.5931345911664m },
                    { 29, new DateTime(2009, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 1, 1, 1, "Radovanović", 104.826935150114m },
                    { 30, new DateTime(2009, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 1, 3, 0, "Ivanović", 97.6079777523912m },
                    { 31, new DateTime(2009, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 1, 7, 1, "Anić", 117.1120858179m },
                    { 32, new DateTime(2002, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 1, 6, 0, "Radovanović", 115.394585614742m },
                    { 33, new DateTime(2001, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 1, 1, 1, "Aleksić", 104.343361102204m },
                    { 34, new DateTime(1995, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 1, 6, 1, "Ivanović", 58.2808705504429m },
                    { 35, new DateTime(2006, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 1, 6, 1, "Nikolić", 110.407431083921m },
                    { 36, new DateTime(2008, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 1, 1, 1, "Nikolić", 117.535381800279m },
                    { 37, new DateTime(2000, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 1, 0, 1, "Veljković", 96.6635531823447m },
                    { 38, new DateTime(2005, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 1, 4, 1, "Dragić", 56.034298621134m },
                    { 39, new DateTime(2009, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 1, 0, 1, "Ivanović", 44.1839581374936m },
                    { 40, new DateTime(1996, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 1, 7, 0, "Ivanović", 61.6528200458981m },
                    { 41, new DateTime(2003, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 2, 2, 0, "Slobodanović", 119.946965426182m },
                    { 42, new DateTime(2009, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 2, 4, 1, "Ivanović", 87.4441595596467m },
                    { 43, new DateTime(1999, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 2, 2, 0, "Anić", 110.451544854069m },
                    { 44, new DateTime(1990, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 2, 4, 1, "Šaš", 63.8682467974109m },
                    { 45, new DateTime(2004, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 2, 7, 0, "Nikolić", 92.4418252950729m },
                    { 46, new DateTime(1990, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 2, 5, 0, "Slobodanović", 67.2640798367858m },
                    { 47, new DateTime(1997, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 2, 1, 0, "Dragić", 67.5101437920286m },
                    { 48, new DateTime(1996, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 2, 0, 1, "Veljković", 93.2159694904536m },
                    { 49, new DateTime(2010, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 2, 0, 0, "Stefanović", 68.1052904706939m },
                    { 50, new DateTime(1993, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 2, 0, 1, "Ivanović", 91.515621715931m },
                    { 51, new DateTime(1994, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 2, 5, 1, "Veljković", 91.3493616373042m },
                    { 52, new DateTime(1998, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 2, 1, 1, "Veljković", 74.282268413474m },
                    { 53, new DateTime(2004, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 2, 5, 1, "Radovanović", 72.9092430849137m },
                    { 54, new DateTime(1996, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 2, 6, 1, "Petrović", 83.2326384835097m },
                    { 55, new DateTime(2005, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 2, 7, 1, "Radovanović", 76.1214494500875m },
                    { 56, new DateTime(1998, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 2, 1, 1, "Marković", 73.6124443419336m },
                    { 57, new DateTime(2010, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 2, 2, 1, "Marković", 76.9033326007907m },
                    { 58, new DateTime(1992, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 2, 6, 0, "Nikolić", 55.0723536382766m },
                    { 59, new DateTime(2000, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 2, 7, 0, "Milošević", 56.6737225356855m },
                    { 60, new DateTime(2007, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 2, 2, 1, "Veljković", 80.4041502440368m },
                    { 61, new DateTime(2003, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 2, 4, 0, "Šaš", 113.558408875744m },
                    { 62, new DateTime(1997, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 2, 0, 0, "Ivanović", 48.7564297061211m },
                    { 63, new DateTime(2009, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 2, 6, 1, "Petrović", 106.170050905165m },
                    { 64, new DateTime(2006, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 2, 4, 0, "Anić", 63.0756097766923m },
                    { 65, new DateTime(1991, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 2, 6, 0, "Veljković", 82.4312828306254m },
                    { 66, new DateTime(2004, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 2, 2, 1, "Šaš", 111.185468095907m },
                    { 67, new DateTime(2007, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 2, 6, 0, "Slobodanović", 115.323309821693m },
                    { 68, new DateTime(2009, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 2, 1, 1, "Slobodanović", 107.83116038322m },
                    { 69, new DateTime(2007, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 2, 7, 1, "Zoranović", 75.5088083983906m },
                    { 70, new DateTime(1997, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 2, 7, 0, "Zoranović", 86.0264814114321m },
                    { 71, new DateTime(1997, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 2, 3, 1, "Zoranović", 108.005172045904m },
                    { 72, new DateTime(2008, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 2, 7, 0, "Anić", 80.990037266626m },
                    { 73, new DateTime(1996, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 2, 1, 0, "Veljković", 50.3710154119744m },
                    { 74, new DateTime(1999, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 2, 4, 1, "Ivanović", 70.5843233832085m },
                    { 75, new DateTime(2000, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, 4, 1, "Milošević", 89.5155648372674m },
                    { 76, new DateTime(2009, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 3, 7, 0, "Šaš", 110.533809508446m },
                    { 77, new DateTime(2007, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 3, 0, 0, "Nikolić", 109.778355839559m },
                    { 78, new DateTime(2006, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 3, 2, 1, "Zoranović", 111.185734007128m },
                    { 79, new DateTime(2002, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 3, 6, 1, "Veljković", 76.7764673925826m },
                    { 80, new DateTime(1997, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 3, 0, 0, "Stefanović", 51.2226238526509m },
                    { 81, new DateTime(1997, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, 5, 0, "Dragić", 77.4795975710636m },
                    { 82, new DateTime(1997, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 3, 7, 0, "Slobodanović", 105.156268470528m },
                    { 83, new DateTime(1998, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 3, 0, 0, "Stefanović", 84.2936601696041m },
                    { 84, new DateTime(2005, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 3, 3, 0, "Aleksić", 88.2707250715563m },
                    { 85, new DateTime(1992, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 3, 1, 1, "Zoranović", 77.8431169864922m },
                    { 86, new DateTime(1996, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 3, 3, 1, "Anić", 97.7082046017554m },
                    { 87, new DateTime(1993, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 3, 2, 1, "Milošević", 90.3587253626244m },
                    { 88, new DateTime(2003, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, 1, 0, "Stefanović", 62.0238971812762m },
                    { 89, new DateTime(1993, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 3, 1, 0, "Anić", 57.9686638424027m },
                    { 90, new DateTime(1990, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 3, 0, 1, "Šaš", 75.3062592611212m },
                    { 91, new DateTime(2001, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 3, 6, 1, "Ivanović", 93.722955535037m },
                    { 92, new DateTime(2008, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 3, 0, 1, "Radovanović", 109.411488766508m },
                    { 93, new DateTime(1992, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 3, 0, 0, "Stefanović", 61.5471301700674m },
                    { 94, new DateTime(2003, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 3, 3, 0, "Ivanović", 90.1677416498622m },
                    { 95, new DateTime(2008, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, 2, 0, "Bojanić", 85.3880632507559m },
                    { 96, new DateTime(2009, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, 4, 0, "Marković", 63.3274133984593m },
                    { 97, new DateTime(1999, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 3, 1, 0, "Zoranović", 104.014462485916m },
                    { 98, new DateTime(1990, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 3, 1, 1, "Ivanović", 43.8321510347687m },
                    { 99, new DateTime(2007, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 3, 1, 1, "Anić", 110.745568122131m },
                    { 100, new DateTime(2005, 3, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 3, 1, 1, "Nikolić", 79.2577732164682m },
                    { 101, new DateTime(1994, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 3, 2, 0, "Dragić", 73.251884446131m },
                    { 102, new DateTime(2004, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 3, 2, 0, "Bojanić", 41.2134164204883m },
                    { 103, new DateTime(2009, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 3, 0, 0, "Nikolić", 43.0089018880431m },
                    { 104, new DateTime(2000, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 3, 7, 0, "Nikolić", 117.436979113816m },
                    { 105, new DateTime(2007, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 3, 0, 0, "Veljković", 45.083197916431m },
                    { 106, new DateTime(2004, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 3, 6, 0, "Nikolić", 65.4005195691253m },
                    { 107, new DateTime(2007, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 3, 6, 1, "Ivanović", 40.5161039161105m },
                    { 108, new DateTime(2005, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 3, 1, 1, "Radovanović", 86.965758710618m },
                    { 109, new DateTime(1997, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 3, 3, 1, "Ivanović", 77.8661979166168m },
                    { 110, new DateTime(2000, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 3, 5, 1, "Marković", 115.721064207946m },
                    { 111, new DateTime(2002, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 3, 5, 1, "Anić", 83.0615307218682m },
                    { 112, new DateTime(2003, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 3, 5, 1, "Aleksić", 53.4636258396616m },
                    { 113, new DateTime(2002, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 3, 6, 1, "Marković", 116.114329470375m },
                    { 114, new DateTime(1998, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, 0, 0, "Anić", 47.9646104238763m },
                    { 115, new DateTime(2010, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 3, 5, 1, "Šaš", 119.172578714403m },
                    { 116, new DateTime(1998, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 3, 6, 1, "Nikolić", 46.1491309134984m },
                    { 117, new DateTime(2010, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 3, 0, 1, "Bojanić", 102.284531622326m },
                    { 118, new DateTime(2001, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 3, 0, 1, "Slobodanović", 79.1929947394845m },
                    { 119, new DateTime(1995, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 3, 3, 0, "Bojanić", 51.0127861476563m },
                    { 120, new DateTime(1990, 3, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 3, 5, 1, "Anić", 97.1605790300111m },
                    { 121, new DateTime(2004, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 3, 7, 1, "Radovanović", 104.715745367443m },
                    { 122, new DateTime(1994, 7, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 3, 0, 0, "Aleksić", 106.774897196691m },
                    { 123, new DateTime(1990, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 3, 7, 0, "Slobodanović", 88.6153860616569m },
                    { 124, new DateTime(2008, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 3, 7, 0, "Stefanović", 81.9379548923755m },
                    { 125, new DateTime(2006, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 4, 5, 1, "Marković", 101.328050038464m },
                    { 126, new DateTime(1994, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 4, 4, 1, "Šaš", 102.580588042075m },
                    { 127, new DateTime(1997, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 4, 5, 0, "Zoranović", 42.8161711258889m },
                    { 128, new DateTime(1993, 4, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 4, 5, 0, "Bojanić", 97.5115884735769m },
                    { 129, new DateTime(2004, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 4, 3, 1, "Anić", 68.1168572735586m },
                    { 130, new DateTime(2005, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 4, 6, 1, "Veljković", 59.2458935544108m },
                    { 131, new DateTime(2000, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 4, 6, 0, "Radovanović", 47.1356612104623m },
                    { 132, new DateTime(2001, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 4, 5, 0, "Milošević", 79.7483149355968m },
                    { 133, new DateTime(1994, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 4, 4, 0, "Stefanović", 64.8351536806836m },
                    { 134, new DateTime(1997, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 4, 0, 0, "Aleksić", 52.3728434799113m },
                    { 135, new DateTime(2000, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 4, 2, 1, "Zoranović", 70.7423765355453m },
                    { 136, new DateTime(1990, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 4, 2, 1, "Anić", 58.4504431199517m },
                    { 137, new DateTime(2007, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 4, 4, 0, "Ivanović", 119.671394154276m },
                    { 138, new DateTime(1999, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 4, 2, 1, "Petrović", 60.2987181862345m },
                    { 139, new DateTime(1991, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 4, 6, 0, "Ivanović", 76.772833297389m },
                    { 140, new DateTime(2001, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 4, 0, 0, "Dragić", 113.05506366913m },
                    { 141, new DateTime(2003, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 4, 1, 1, "Zoranović", 94.7415198640626m },
                    { 142, new DateTime(2009, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 4, 4, 1, "Slobodanović", 48.9137642872118m },
                    { 143, new DateTime(2007, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 4, 0, 0, "Nikolić", 94.5312548682705m },
                    { 144, new DateTime(2000, 6, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 4, 5, 1, "Slobodanović", 68.8290900498764m },
                    { 145, new DateTime(1995, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 4, 3, 0, "Šaš", 88.6892989132038m },
                    { 146, new DateTime(1993, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 4, 2, 1, "Slobodanović", 109.028146820622m },
                    { 147, new DateTime(1991, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 4, 6, 1, "Nikolić", 107.688184002269m },
                    { 148, new DateTime(2001, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 4, 0, 1, "Radovanović", 91.5489174293116m },
                    { 149, new DateTime(1999, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 4, 6, 0, "Anić", 93.6543025326236m },
                    { 150, new DateTime(1991, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 4, 7, 0, "Stefanović", 80.8571659591315m },
                    { 151, new DateTime(1996, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 4, 4, 0, "Slobodanović", 47.90852185707m },
                    { 152, new DateTime(1991, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 4, 5, 1, "Radovanović", 49.4565543203878m },
                    { 153, new DateTime(2009, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 4, 1, 1, "Stefanović", 112.950764742191m },
                    { 154, new DateTime(2008, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 4, 0, 0, "Ivanović", 106.508996294117m },
                    { 155, new DateTime(1990, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 4, 3, 0, "Šaš", 111.429702933612m },
                    { 156, new DateTime(2000, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 4, 3, 0, "Dragić", 106.808446490582m },
                    { 157, new DateTime(2010, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 4, 2, 0, "Anić", 99.9199677537754m },
                    { 158, new DateTime(1999, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 4, 7, 0, "Nikolić", 104.480452046022m },
                    { 159, new DateTime(1993, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 4, 7, 0, "Radovanović", 110.608137431838m },
                    { 160, new DateTime(2006, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 4, 5, 1, "Dragić", 111.838725652471m },
                    { 161, new DateTime(1994, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 4, 3, 1, "Aleksić", 41.5501663841075m },
                    { 162, new DateTime(2007, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 4, 4, 0, "Milošević", 110.392310279604m },
                    { 163, new DateTime(2006, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 4, 3, 0, "Zoranović", 77.5396058138179m },
                    { 164, new DateTime(1990, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 4, 4, 1, "Radovanović", 84.860422743885m },
                    { 165, new DateTime(2002, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 4, 3, 1, "Slobodanović", 98.9518363303281m },
                    { 166, new DateTime(1998, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 4, 7, 1, "Aleksić", 65.1747948421048m },
                    { 167, new DateTime(1990, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 4, 5, 1, "Stefanović", 64.7866078954128m },
                    { 168, new DateTime(2009, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 4, 5, 1, "Nikolić", 51.4166053065176m },
                    { 169, new DateTime(1990, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 4, 7, 0, "Šaš", 56.7582584623053m },
                    { 170, new DateTime(2006, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 4, 0, 0, "Petrović", 70.8952241534811m },
                    { 171, new DateTime(1999, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 4, 4, 1, "Nikolić", 108.305830987313m },
                    { 172, new DateTime(2008, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 4, 2, 0, "Šaš", 102.135106801118m },
                    { 173, new DateTime(2008, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 4, 7, 0, "Veljković", 45.8926370767377m },
                    { 174, new DateTime(2001, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 5, 4, 1, "Anić", 98.9456039569087m },
                    { 175, new DateTime(1994, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 5, 5, 1, "Nikolić", 91.630892628632m },
                    { 176, new DateTime(1997, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 5, 1, 0, "Ivanović", 103.503948554166m },
                    { 177, new DateTime(2005, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 5, 6, 0, "Zoranović", 81.4675785421709m },
                    { 178, new DateTime(2008, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 5, 2, 0, "Veljković", 92.939499566769m },
                    { 179, new DateTime(2003, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 5, 2, 0, "Stefanović", 81.3174364535685m },
                    { 180, new DateTime(2007, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 5, 4, 1, "Bojanić", 114.286080670676m },
                    { 181, new DateTime(1992, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 5, 3, 1, "Petrović", 86.8697393531304m },
                    { 182, new DateTime(2004, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 5, 0, 1, "Zoranović", 88.502234019573m },
                    { 183, new DateTime(1996, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 5, 4, 0, "Petrović", 65.6305350110077m },
                    { 184, new DateTime(1993, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 5, 0, 1, "Nikolić", 114.17016755518m },
                    { 185, new DateTime(2007, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 5, 6, 0, "Stefanović", 100.888274377626m },
                    { 186, new DateTime(1997, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 5, 0, 1, "Šaš", 116.683884894794m },
                    { 187, new DateTime(1994, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 5, 3, 1, "Veljković", 110.570366378208m },
                    { 188, new DateTime(1994, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 5, 2, 0, "Milošević", 67.0902742571618m },
                    { 189, new DateTime(1993, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 5, 6, 0, "Bojanić", 107.878220224696m },
                    { 190, new DateTime(1994, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 5, 0, 0, "Dragić", 95.7810312769288m },
                    { 191, new DateTime(1991, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 5, 7, 0, "Nikolić", 49.3252302377137m },
                    { 192, new DateTime(1992, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 5, 1, 0, "Ivanović", 100.104864789222m },
                    { 193, new DateTime(2010, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 5, 2, 1, "Ivanović", 101.803537039926m },
                    { 194, new DateTime(2009, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 5, 3, 0, "Petrović", 96.5385077411954m },
                    { 195, new DateTime(1990, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 5, 3, 0, "Slobodanović", 60.194887043999m },
                    { 196, new DateTime(2002, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 5, 5, 1, "Aleksić", 48.4953286538344m },
                    { 197, new DateTime(1990, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 5, 2, 0, "Dragić", 117.459831646392m },
                    { 198, new DateTime(1996, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 6, 5, 1, "Nikolić", 44.8482802905367m },
                    { 199, new DateTime(1992, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 6, 6, 0, "Ivanović", 77.7019005071846m },
                    { 200, new DateTime(2009, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 6, 1, 0, "Milošević", 98.4476642210258m },
                    { 201, new DateTime(2001, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 6, 6, 0, "Zoranović", 71.158196232821m },
                    { 202, new DateTime(2010, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 6, 6, 0, "Nikolić", 73.446844757277m },
                    { 203, new DateTime(2006, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 6, 7, 0, "Zoranović", 97.4744966148746m },
                    { 204, new DateTime(1996, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 6, 4, 1, "Bojanić", 51.0380055806777m },
                    { 205, new DateTime(2005, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 6, 2, 0, "Šaš", 116.291622294249m },
                    { 206, new DateTime(2006, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 6, 5, 0, "Slobodanović", 99.1306291423415m },
                    { 207, new DateTime(2001, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 6, 3, 0, "Anić", 40.851020664373m },
                    { 208, new DateTime(1997, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 6, 1, 0, "Aleksić", 46.2539412482893m },
                    { 209, new DateTime(2010, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 6, 5, 1, "Bojanić", 57.5731026090556m },
                    { 210, new DateTime(1994, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 6, 1, 0, "Radovanović", 47.7342244646206m },
                    { 211, new DateTime(1993, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 6, 7, 1, "Bojanić", 114.400902015344m },
                    { 212, new DateTime(1993, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 6, 2, 0, "Dragić", 71.7859689666824m },
                    { 213, new DateTime(1997, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 6, 7, 1, "Anić", 47.7206688037704m },
                    { 214, new DateTime(2004, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 6, 4, 0, "Ivanović", 100.63297621004m },
                    { 215, new DateTime(1992, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 6, 6, 1, "Petrović", 64.8404000442663m },
                    { 216, new DateTime(2010, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 6, 3, 0, "Aleksić", 88.1940072626779m },
                    { 217, new DateTime(1998, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 6, 6, 1, "Petrović", 62.4422940343815m },
                    { 218, new DateTime(1999, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 6, 0, 1, "Milošević", 51.7602505962179m },
                    { 219, new DateTime(2002, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 6, 0, 1, "Zoranović", 43.2377515748319m },
                    { 220, new DateTime(1993, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stefan", 6, 7, 0, "Slobodanović", 84.8437199950422m },
                    { 221, new DateTime(2004, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 6, 2, 1, "Milošević", 49.7766902343261m },
                    { 222, new DateTime(2002, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 6, 0, 1, "Radovanović", 94.835985775495m },
                    { 223, new DateTime(2010, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 7, 4, 1, "Stefanović", 115.805195158257m },
                    { 224, new DateTime(2002, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 7, 0, 0, "Ivanović", 52.4806170596185m },
                    { 225, new DateTime(2010, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, 5, 0, "Aleksić", 67.0703754700117m },
                    { 226, new DateTime(2002, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 7, 7, 0, "Aleksić", 67.2034859411435m },
                    { 227, new DateTime(2001, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 7, 4, 0, "Bojanić", 62.1215077965155m },
                    { 228, new DateTime(2006, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 7, 1, 1, "Slobodanović", 59.711205521464m },
                    { 229, new DateTime(2002, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 7, 7, 1, "Zoranović", 74.773844235937m },
                    { 230, new DateTime(2003, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 7, 1, 1, "Slobodanović", 91.3729330018968m },
                    { 231, new DateTime(2008, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 7, 3, 1, "Petrović", 55.4239961204231m },
                    { 232, new DateTime(1999, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 7, 2, 0, "Dragić", 118.64267028805m },
                    { 233, new DateTime(2002, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 7, 5, 1, "Veljković", 89.3942271030481m },
                    { 234, new DateTime(1993, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 7, 0, 0, "Zoranović", 62.7570183681124m },
                    { 235, new DateTime(1997, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 7, 7, 1, "Anić", 117.439554481506m },
                    { 236, new DateTime(2002, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 7, 2, 0, "Marković", 40.6760683658887m },
                    { 237, new DateTime(1996, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, 0, 0, "Stefanović", 69.1020404310441m },
                    { 238, new DateTime(2001, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 7, 6, 1, "Stefanović", 97.7030873567346m },
                    { 239, new DateTime(1992, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 7, 7, 0, "Slobodanović", 72.0919134989809m },
                    { 240, new DateTime(1992, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 7, 2, 0, "Veljković", 117.522267027536m },
                    { 241, new DateTime(2000, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, 4, 0, "Petrović", 67.2188719116239m },
                    { 242, new DateTime(1995, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 7, 4, 0, "Radovanović", 62.5306790054453m },
                    { 243, new DateTime(2006, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 7, 0, 0, "Stefanović", 73.3943938246902m },
                    { 244, new DateTime(1994, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 7, 7, 1, "Ivanović", 41.3919356471821m },
                    { 245, new DateTime(1991, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 7, 4, 0, "Milošević", 61.5483819048611m },
                    { 246, new DateTime(1990, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 7, 2, 1, "Anić", 114.69176288447m },
                    { 247, new DateTime(2004, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 7, 3, 1, "Šaš", 67.5757639238498m },
                    { 248, new DateTime(1994, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, 3, 0, "Slobodanović", 94.9952594074398m },
                    { 249, new DateTime(2002, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 7, 4, 1, "Milošević", 67.2548060991125m },
                    { 250, new DateTime(1995, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 7, 2, 0, "Marković", 61.7615214836604m },
                    { 251, new DateTime(2009, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 7, 0, 1, "Marković", 80.639748815745m },
                    { 252, new DateTime(1990, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 7, 1, 0, "Milošević", 114.479225387089m },
                    { 253, new DateTime(2005, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 7, 7, 0, "Marković", 113.873366338142m },
                    { 254, new DateTime(2000, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 7, 6, 0, "Stefanović", 73.2386726668284m },
                    { 255, new DateTime(2000, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 7, 6, 1, "Zoranović", 113.797451068553m },
                    { 256, new DateTime(2001, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 7, 1, 0, "Milošević", 42.9194084195976m },
                    { 257, new DateTime(2004, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 7, 2, 0, "Radovanović", 103.316343232671m },
                    { 258, new DateTime(2006, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 7, 1, 0, "Radovanović", 74.5053721752508m },
                    { 259, new DateTime(1992, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 7, 2, 1, "Petrović", 49.372203130914m },
                    { 260, new DateTime(1995, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 7, 2, 0, "Bojanić", 65.4821769266772m },
                    { 261, new DateTime(1994, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 7, 2, 0, "Dragić", 104.5948494154m },
                    { 262, new DateTime(2006, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 7, 4, 0, "Anić", 66.1874894174689m },
                    { 263, new DateTime(1990, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 7, 6, 0, "Petrović", 40.5428876730348m },
                    { 264, new DateTime(2003, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 7, 4, 0, "Slobodanović", 109.617526638143m },
                    { 265, new DateTime(2004, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 7, 7, 1, "Nikolić", 83.0450592763m },
                    { 266, new DateTime(1995, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 7, 6, 0, "Marković", 74.4774051171157m },
                    { 267, new DateTime(2002, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 8, 1, 0, "Petrović", 107.800662474614m },
                    { 268, new DateTime(2006, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 8, 0, 1, "Veljković", 89.5551796488255m },
                    { 269, new DateTime(1991, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 8, 4, 1, "Milošević", 79.1077362555581m },
                    { 270, new DateTime(2003, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 8, 7, 1, "Šaš", 97.8173199192701m },
                    { 271, new DateTime(1996, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 8, 4, 1, "Ivanović", 52.6096409245439m },
                    { 272, new DateTime(1995, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 8, 7, 0, "Aleksić", 98.4088366005611m },
                    { 273, new DateTime(2000, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 8, 4, 1, "Šaš", 43.5513804124442m },
                    { 274, new DateTime(2003, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 8, 6, 1, "Zoranović", 84.1235843133757m },
                    { 275, new DateTime(2003, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 8, 6, 1, "Radovanović", 105.704575472374m },
                    { 276, new DateTime(1996, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 8, 6, 1, "Anić", 46.4513269469381m },
                    { 277, new DateTime(1992, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 8, 4, 1, "Zoranović", 94.2677777140717m },
                    { 278, new DateTime(2010, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, 1, 1, "Nikolić", 52.0995218735652m },
                    { 279, new DateTime(1995, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 8, 3, 1, "Marković", 102.669102094448m },
                    { 280, new DateTime(1998, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 8, 0, 0, "Dragić", 101.062173909071m },
                    { 281, new DateTime(2001, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 8, 0, 1, "Petrović", 67.3999484383501m },
                    { 282, new DateTime(1991, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 8, 4, 1, "Ivanović", 82.8880483856835m },
                    { 283, new DateTime(1995, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, 6, 1, "Veljković", 117.451719379729m },
                    { 284, new DateTime(1996, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 8, 5, 0, "Šaš", 116.153469046649m },
                    { 285, new DateTime(2004, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 8, 1, 1, "Zoranović", 59.8609320166804m },
                    { 286, new DateTime(2005, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 8, 1, 0, "Slobodanović", 52.068899428504m },
                    { 287, new DateTime(1996, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 8, 4, 0, "Aleksić", 51.0549553162674m },
                    { 288, new DateTime(2000, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 8, 0, 0, "Radovanović", 81.2524484290054m },
                    { 289, new DateTime(2004, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, 1, 1, "Šaš", 45.6473738726449m },
                    { 290, new DateTime(2001, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 8, 5, 0, "Dragić", 102.542195610023m },
                    { 291, new DateTime(2009, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 8, 0, 0, "Aleksić", 102.784511476189m },
                    { 292, new DateTime(1998, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 8, 6, 1, "Radovanović", 117.9612255832m },
                    { 293, new DateTime(1998, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 8, 2, 0, "Nikolić", 56.8612212766247m },
                    { 294, new DateTime(2006, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 8, 3, 0, "Anić", 110.656535323084m },
                    { 295, new DateTime(2001, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 8, 3, 0, "Nikolić", 88.2966169939826m },
                    { 296, new DateTime(2004, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, 7, 1, "Aleksić", 119.5992498843m },
                    { 297, new DateTime(2002, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 8, 4, 0, "Zoranović", 97.4245085089582m },
                    { 298, new DateTime(1990, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 8, 0, 0, "Zoranović", 61.6001218285412m },
                    { 299, new DateTime(1993, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sonja", 8, 3, 1, "Dragić", 74.2819337706463m },
                    { 300, new DateTime(2009, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 8, 1, 1, "Stefanović", 86.9069869289673m },
                    { 301, new DateTime(1992, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 8, 1, 1, "Nikolić", 94.1556568323428m },
                    { 302, new DateTime(1999, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 8, 0, 0, "Anić", 59.1155651673281m },
                    { 303, new DateTime(2002, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 8, 3, 1, "Radovanović", 68.4793308137354m },
                    { 304, new DateTime(1999, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 8, 6, 1, "Aleksić", 101.054164013385m },
                    { 305, new DateTime(2007, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 8, 3, 1, "Aleksić", 44.8086997889023m },
                    { 306, new DateTime(2003, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 8, 3, 1, "Radovanović", 41.6744155444551m },
                    { 307, new DateTime(2002, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 8, 4, 0, "Bojanić", 83.8834756817126m },
                    { 308, new DateTime(1998, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 8, 7, 1, "Dragić", 90.7605488089661m },
                    { 309, new DateTime(2006, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 8, 2, 1, "Ivanović", 61.6961956870259m },
                    { 310, new DateTime(2001, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 8, 0, 1, "Nikolić", 50.7117142950705m },
                    { 311, new DateTime(2005, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 9, 3, 1, "Radovanović", 119.689873531316m },
                    { 312, new DateTime(2000, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 9, 6, 1, "Anić", 43.8830487075648m },
                    { 313, new DateTime(2001, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 9, 2, 0, "Zoranović", 74.0466157132977m },
                    { 314, new DateTime(2009, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 9, 2, 1, "Nikolić", 43.4298168511269m },
                    { 315, new DateTime(2007, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 9, 0, 1, "Stefanović", 113.798586276266m },
                    { 316, new DateTime(2005, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vesna", 9, 6, 1, "Veljković", 112.501219544793m },
                    { 317, new DateTime(2009, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 9, 2, 0, "Dragić", 101.865509516497m },
                    { 318, new DateTime(1990, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 9, 4, 1, "Anić", 58.5026174497337m },
                    { 319, new DateTime(1994, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 9, 1, 1, "Marković", 84.5839556514211m },
                    { 320, new DateTime(1994, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 9, 0, 0, "Veljković", 109.746157596701m },
                    { 321, new DateTime(1990, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 9, 6, 0, "Radovanović", 116.617912387763m },
                    { 322, new DateTime(2010, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 9, 6, 0, "Zoranović", 54.6332114630533m },
                    { 323, new DateTime(1991, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 9, 4, 1, "Ivanović", 46.7414074795048m },
                    { 324, new DateTime(2005, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 9, 2, 0, "Slobodanović", 109.683703477347m },
                    { 325, new DateTime(1998, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 9, 1, 1, "Veljković", 63.5344867890396m },
                    { 326, new DateTime(2000, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 9, 6, 0, "Bojanić", 99.4363872238604m },
                    { 327, new DateTime(1994, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 9, 7, 1, "Radovanović", 111.641544882041m },
                    { 328, new DateTime(1993, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, 7, 1, "Aleksić", 74.2075158814935m },
                    { 329, new DateTime(1992, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 9, 0, 0, "Veljković", 116.749121172702m },
                    { 330, new DateTime(1995, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 9, 5, 0, "Ivanović", 43.7693146633773m },
                    { 331, new DateTime(2003, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bojan", 9, 0, 0, "Marković", 99.3246722125097m },
                    { 332, new DateTime(1998, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 9, 2, 0, "Šaš", 64.9244264256789m },
                    { 333, new DateTime(2007, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, 6, 1, "Milošević", 45.5174327667418m },
                    { 334, new DateTime(2004, 8, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 9, 7, 1, "Šaš", 72.0803886801379m },
                    { 335, new DateTime(2004, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 9, 2, 1, "Ivanović", 57.113364309591m },
                    { 336, new DateTime(2009, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 9, 1, 1, "Slobodanović", 116.749725116766m },
                    { 337, new DateTime(1996, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, 0, 1, "Stefanović", 43.7504862266362m },
                    { 338, new DateTime(1997, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Veljko", 9, 7, 0, "Marković", 51.7058748806388m },
                    { 339, new DateTime(1995, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 9, 1, 0, "Aleksić", 61.9743814794227m },
                    { 340, new DateTime(1991, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 9, 5, 1, "Stefanović", 46.961399059259m },
                    { 341, new DateTime(2002, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marija", 9, 6, 1, "Anić", 100.379358856184m },
                    { 342, new DateTime(2006, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, 0, 1, "Anić", 114.197525342087m },
                    { 343, new DateTime(2005, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 9, 6, 1, "Slobodanović", 94.0064502013877m },
                    { 344, new DateTime(1995, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 9, 6, 1, "Milošević", 88.1627245471639m },
                    { 345, new DateTime(2000, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 9, 3, 1, "Petrović", 51.4708147251377m },
                    { 346, new DateTime(2003, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 9, 4, 1, "Milošević", 74.8744276328359m },
                    { 347, new DateTime(1995, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nikola", 9, 0, 0, "Šaš", 105.294511646635m },
                    { 348, new DateTime(1997, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 9, 5, 1, "Dragić", 96.9201171290689m },
                    { 349, new DateTime(2001, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 9, 6, 0, "Šaš", 53.8557694544344m },
                    { 350, new DateTime(1997, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 9, 3, 1, "Zoranović", 92.9672270887379m },
                    { 351, new DateTime(2004, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana", 9, 0, 1, "Šaš", 113.198899809829m },
                    { 352, new DateTime(1993, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 9, 1, 0, "Petrović", 98.5413408552023m },
                    { 353, new DateTime(2008, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 9, 2, 1, "Nikolić", 73.7295640044518m },
                    { 354, new DateTime(2002, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 9, 1, 0, "Veljković", 43.2664189130377m },
                    { 355, new DateTime(1991, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 9, 6, 1, "Veljković", 119.153329170846m },
                    { 356, new DateTime(2000, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 9, 6, 1, "Slobodanović", 97.3166159807316m },
                    { 357, new DateTime(1998, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 9, 6, 0, "Aleksić", 59.5823266448371m },
                    { 358, new DateTime(2004, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 10, 3, 0, "Veljković", 81.7592364371564m },
                    { 359, new DateTime(1992, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jelena", 10, 6, 1, "Radovanović", 45.2909430513582m },
                    { 360, new DateTime(1993, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Svetlana", 10, 3, 1, "Slobodanović", 89.0098405485087m },
                    { 361, new DateTime(1999, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 10, 3, 0, "Nikolić", 43.4310025737765m },
                    { 362, new DateTime(2004, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 10, 7, 0, "Veljković", 62.3131115093423m },
                    { 363, new DateTime(1993, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 10, 6, 1, "Zoranović", 99.4028143861344m },
                    { 364, new DateTime(2002, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandra", 10, 4, 1, "Anić", 56.0425135567982m },
                    { 365, new DateTime(2004, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radovan", 10, 6, 0, "Bojanić", 103.771951004757m },
                    { 366, new DateTime(2010, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Miloš", 10, 6, 0, "Slobodanović", 58.6952353355918m },
                    { 367, new DateTime(1993, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 10, 4, 0, "Petrović", 62.2193993731492m },
                    { 368, new DateTime(2003, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milica", 10, 5, 1, "Milošević", 65.8483824626768m },
                    { 369, new DateTime(2009, 3, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 10, 7, 1, "Petrović", 64.1631357111796m },
                    { 370, new DateTime(2007, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milan", 10, 3, 0, "Bojanić", 63.0186009514232m },
                    { 371, new DateTime(2006, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 10, 2, 1, "Ivanović", 61.7549238082743m },
                    { 372, new DateTime(2010, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 10, 7, 0, "Anić", 53.705950385754m },
                    { 373, new DateTime(2001, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Katarina", 10, 0, 1, "Aleksić", 100.502235396068m },
                    { 374, new DateTime(2010, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 10, 0, 1, "Petrović", 103.633499212392m },
                    { 375, new DateTime(2006, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 10, 6, 1, "Veljković", 89.869657927132m },
                    { 376, new DateTime(2005, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petar", 10, 4, 0, "Radovanović", 70.7764074349666m },
                    { 377, new DateTime(2003, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivan", 10, 3, 0, "Zoranović", 81.7424522162147m },
                    { 378, new DateTime(1997, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tatjana", 10, 4, 1, "Radovanović", 63.2045414779356m },
                    { 379, new DateTime(2003, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zorica", 10, 6, 1, "Veljković", 55.7781657650034m },
                    { 380, new DateTime(1991, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slobodan", 10, 6, 0, "Šaš", 53.3402221339476m },
                    { 381, new DateTime(1995, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 10, 7, 1, "Petrović", 109.150871033385m },
                    { 382, new DateTime(2005, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Zoran", 10, 5, 0, "Stefanović", 46.9588528233389m },
                    { 383, new DateTime(2005, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Marko", 10, 6, 0, "Milošević", 71.09941379684m },
                    { 384, new DateTime(1991, 7, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 10, 6, 1, "Petrović", 51.9404314513972m },
                    { 385, new DateTime(2006, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dragana", 10, 4, 0, "Milošević", 82.7813957458275m },
                    { 386, new DateTime(1991, 3, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Natasa", 10, 1, 1, "Šaš", 118.824334367562m },
                    { 387, new DateTime(2002, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aleksandar", 10, 3, 0, "Marković", 119.748753756168m },
                    { 388, new DateTime(2010, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saša", 10, 1, 0, "Bojanić", 69.4911064344883m },
                    { 389, new DateTime(1990, 6, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ivana", 10, 7, 1, "Nikolić", 85.0034632743352m },
                    { 390, new DateTime(1998, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dubravka", 10, 2, 1, "Ivanović", 45.9995802519841m }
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
                    { 261, 310, 2, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 325);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 326);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 327);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 328);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 329);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 330);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 335);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 336);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 337);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 338);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 339);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 340);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 345);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 346);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 347);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 348);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 349);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 355);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 356);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 357);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 358);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 359);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 360);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 364);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 365);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 366);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 367);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 368);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 369);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 370);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 375);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 376);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 377);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 378);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 379);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 380);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 384);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 385);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 386);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 387);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 388);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 389);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 390);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "TurnirTakmicari",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "Takmicari",
                keyColumn: "Id",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Turniri",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Klubovi",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
