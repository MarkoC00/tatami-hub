using Diplomski.Domen.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Podaci
{
    /// <summary>
    /// Seed data for database initialization
    /// Contains 10 clubs with 20-50 competitors each and 2 tournaments with enrollments
    /// </summary>
    public static class DataSeed
    {
        public static void SeedData(this ModelBuilder modelBuilder)
        {
            // ===== SEED KLUBOVI (10 clubs) =====
            var klubovi = new List<Klub>
            {
                new Klub
                {
                    Id = 1,
                    Naziv = "Judo Klub Beograda",
                    Grad = "Beograd",
                    Drzava = "Srbija",
                    Adresa = "Bul. Milutina Milankovića 18",
                    PostanskiBroj = 11000,
                    Email = "info@judoklubbeograda.rs",
                    BrojTelefona = "+381 11 123-4567",
                    Trener = "Marko Marković"
                },
                new Klub
                {
                    Id = 2,
                    Naziv = "Karate Klub Vojin",
                    Grad = "Novi Sad",
                    Drzava = "Srbija",
                    Adresa = "Gospodska 15",
                    PostanskiBroj = 21000,
                    Email = "kontakt@karatevojin.rs",
                    BrojTelefona = "+381 21 456-7890",
                    Trener = "Ana Anić"
                },
                new Klub
                {
                    Id = 3,
                    Naziv = "Taekwondo Klub Energija",
                    Grad = "Niš",
                    Drzava = "Srbija",
                    Adresa = "Oktobarskog ustanka 25",
                    PostanskiBroj = 18000,
                    Email = "info@taekwondoenergija.rs",
                    BrojTelefona = "+381 18 789-0123",
                    Trener = "Ivan Ivanović"
                },
                new Klub
                {
                    Id = 4,
                    Naziv = "BJJ Academy Beograd",
                    Grad = "Beograd",
                    Drzava = "Srbija",
                    Adresa = "Cara Dušana 45",
                    PostanskiBroj = 11000,
                    Email = "academy@bjj-beograd.rs",
                    BrojTelefona = "+381 11 234-5678",
                    Trener = "Petar Petrović"
                },
                new Klub
                {
                    Id = 5,
                    Naziv = "Kickboxing Club Thunder",
                    Grad = "Kragujevac",
                    Drzava = "Srbija",
                    Adresa = "Svetog Save 30",
                    PostanskiBroj = 34000,
                    Email = "contact@kickboxing-thunder.rs",
                    BrojTelefona = "+381 34 345-6789",
                    Trener = "Stefan Stefanović"
                },
                new Klub
                {
                    Id = 6,
                    Naziv = "Kempo Klub Borci",
                    Grad = "Čačak",
                    Drzava = "Srbija",
                    Adresa = "Moše Pijade 12",
                    PostanskiBroj = 32000,
                    Email = "borci@kempo-cacak.rs",
                    BrojTelefona = "+381 32 456-7890",
                    Trener = "Miroslav Mirić"
                },
                new Klub
                {
                    Id = 7,
                    Naziv = "Sambo Klub Beograd",
                    Grad = "Beograd",
                    Drzava = "Srbija",
                    Adresa = "Bul. revolucije 78",
                    PostanskiBroj = 11000,
                    Email = "sambo@sambo-bg.rs",
                    BrojTelefona = "+381 11 567-8901",
                    Trener = "Aleksandar Aleksić"
                },
                new Klub
                {
                    Id = 8,
                    Naziv = "Ušu Klub Beograd",
                    Grad = "Beograd",
                    Drzava = "Srbija",
                    Adresa = "Nemanjina 88",
                    PostanskiBroj = 11000,
                    Email = "info@usuklub.rs",
                    BrojTelefona = "+381 11 678-9012",
                    Trener = "Dragan Dragić"
                },
                new Klub
                {
                    Id = 9,
                    Naziv = "MMA Academy Warriors",
                    Grad = "Zemun",
                    Drzava = "Srbija",
                    Adresa = "Cara Hadžibulata 55",
                    PostanskiBroj = 11080,
                    Email = "warriors@mmaacademy.rs",
                    BrojTelefona = "+381 11 789-0123",
                    Trener = "Filip Filipović"
                },
                new Klub
                {
                    Id = 10,
                    Naziv = "Wushu Klub Zmaj",
                    Grad = "Subotica",
                    Drzava = "Srbija",
                    Adresa = "Korzo 20",
                    PostanskiBroj = 24000,
                    Email = "zmaj@wushu-subotica.rs",
                    BrojTelefona = "+381 24 890-1234",
                    Trener = "Vladimir Vladimirović"
                }
            };

            modelBuilder.Entity<Klub>().HasData(klubovi);

            // ===== SEED TAKMICARI (20-50 per club) =====
            var takmicari = new List<Takmicar>();
            var takmicarId = 1;

            // First and last names for Serbian naming
            var muskiImena = new[] { "Marko", "Ivan", "Petar", "Stefan", "Aleksandar", "Milan", "Nikola", "Dragana", "Radovan", "Veljko", "Bojan", "Slobodan", "Zoran", "Saša", "Miloš" };
            var zenskaImena = new[] { "Ana", "Milica", "Vesna", "Jelena", "Dragana", "Natasa", "Marija", "Ivana", "Dubravka", "Aleksandra", "Katarina", "Sonja", "Zorica", "Tatjana", "Svetlana" };
            var prezimena = new[] { "Marković", "Anić", "Ivanović", "Petrović", "Stefanović", "Aleksić", "Nikolić", "Dragić", "Radovanović", "Veljković", "Bojanić", "Slobodanović", "Zoranović", "Šaš", "Milošević" };

            var pojasiList = new[] { Pojas.beli, Pojas.zuti, Pojas.narandzasti, Pojas.zeleni, Pojas.plavi, Pojas.crveni, Pojas.braon, Pojas.crni };
            var random = new Random(42); // Fixed seed for reproducible data

            // Create competitors for each club
            for (int klubId = 1; klubId <= 10; klubId++)
            {
                int takmicariCount = random.Next(20, 51); // 20-50 competitors per club

                for (int i = 0; i < takmicariCount; i++)
                {
                    bool muski = random.Next(2) == 0;
                    string ime = muski ? muskiImena[random.Next(muskiImena.Length)] : zenskaImena[random.Next(zenskaImena.Length)];
                    string prezime = prezimena[random.Next(prezimena.Length)];

                    // Generate birth date between 1990 and 2010
                    var minDate = new DateTime(1990, 1, 1);
                    var maxDate = new DateTime(2010, 12, 31);
                    int range = (maxDate - minDate).Days;
                    DateTime datumRodjenja = minDate.AddDays(random.Next(range));

                    // Weight between 40kg and 120kg, rounded to 2 decimals
                    decimal tezina = Math.Round((decimal)(40 + random.NextDouble() * 80), 2);

                    takmicari.Add(new Takmicar
                    {
                        Id = takmicarId++,
                        KlubId = klubId,
                        Ime = ime,
                        Prezime = prezime,
                        DatumRodjenja = datumRodjenja,
                        Pol = muski ? Pol.muski : Pol.zenski,
                        Tezina = tezina,
                        Pojas = pojasiList[random.Next(pojasiList.Length)]
                    });
                }
            }

            modelBuilder.Entity<Takmicar>().HasData(takmicari);

            // ===== SEED TURNIRI (2 tournaments) =====
            var today = DateTime.Today;
            var turniri = new List<Turnir>
            {
                new Turnir
                {
                    Id = 1,
                    Naziv = "Svetsko Prvenstvo Judo 2026",
                    Opis = "Međunarodno svetsko takmičenje iz judoa za sve kategorije",
                    Grad = "Beograd",
                    Drzava = "Srbija",
                    Adresa = "Stadion Partizana",
                    MestoOdrzavanja = "Hala Pionir",
                    DatumPocetkaPrijave = today.AddDays(-30),
                    DatumZavrsetkaPrijave = today.AddDays(10),
                    DatumOdrzavanja = today.AddDays(45),
                    DuzinaTrajanja = 3,
                    Organizator = "Judo Savez Srbije",
                    OrganizatorKlub = "Judo Klub Beograda",
                    Email = "svetsko2026@judosrb.rs",
                    KontaktTelefon = "+381 11 100-0001",
                    KontenzacijaPojedinacne = 500,
                    KontenzacijaEkipne = 800,
                    Valuta = Valuta.EUR
                },
                new Turnir
                {
                    Id = 2,
                    Naziv = "Balkansko Karate Prvenstvo 2026",
                    Opis = "Takmičenje karate sportista sa Balkana, sve kategorije",
                    Grad = "Novi Sad",
                    Drzava = "Srbija",
                    Adresa = "Arena Štark",
                    MestoOdrzavanja = "Dvorana Arena Štark",
                    DatumPocetkaPrijave = today.AddDays(-20),
                    DatumZavrsetkaPrijave = today.AddDays(15),
                    DatumOdrzavanja = today.AddDays(50),
                    DuzinaTrajanja = 2,
                    Organizator = "Karate Savez Balkana",
                    OrganizatorKlub = "Karate Klub Vojin",
                    Email = "balkan2026@karate.rs",
                    KontaktTelefon = "+381 21 200-0002",
                    KontenzacijaPojedinacne = 300,
                    KontenzacijaEkipne = 500,
                    Valuta = Valuta.EUR
                }
            };

            modelBuilder.Entity<Turnir>().HasData(turniri);

            // ===== SEED TURNIR TAKMICARI (Registrations) =====
            var turnirTakmicari = new List<TurnirTakmicar>();
            var registrationId = 1;

            // Register competitors from specific clubs to tournaments
            // Tournament 1 (Judo): Register from Judo Klub Beograda, BJJ Academy, Sambo Klub
            var kluboviZaTurnir1 = new[] { 1, 4, 7 }; // Judo Klub, BJJ Academy, Sambo Klub

            // Tournament 2 (Karate): Register from Karate Klub, Taekwondo Klub, Ušu Klub
            var kluboviZaTurnir2 = new[] { 2, 3, 8 }; // Karate Klub, Taekwondo, Ušu Klub

            // Get competitors from relevant clubs for tournament 1
            var takmicariBorza1 = takmicari.Where(t => kluboviZaTurnir1.Contains(t.KlubId)).ToList();
            foreach (var takmicar in takmicariBorza1)
            {
                turnirTakmicari.Add(new TurnirTakmicar
                {
                    Id = registrationId++,
                    TurnirId = 1,
                    TakmicarId = takmicar.Id,
                    TipPrijave = TipPrijave.PojedinacneKate
                });
            }

            // Get competitors from relevant clubs for tournament 2
            var takmicariBorza2 = takmicari.Where(t => kluboviZaTurnir2.Contains(t.KlubId)).ToList();
            foreach (var takmicar in takmicariBorza2)
            {
                turnirTakmicari.Add(new TurnirTakmicar
                {
                    Id = registrationId++,
                    TurnirId = 2,
                    TakmicarId = takmicar.Id,
                    TipPrijave = TipPrijave.EkipnoKate
                });
            }

            modelBuilder.Entity<TurnirTakmicar>().HasData(turnirTakmicari);
        }
    }
}
