using Diplomski.Domen.Interfejsi;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Podaci
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opcije) : base(opcije)
        {
        }

        public DbSet<Diplomski.Domen.Entiteti.Klub> Klubovi { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Takmicar> Takmicari { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Turnir> Turniri { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.TurnirTakmicar> TurnirTakmicari { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Korisnik> Korisnici { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Zreb> Zreb { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.ZrebKategorija> ZrebKategorija { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.PrijavaZrebanja> PrijaveZrebanja { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Sezona> Sezone { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.UzrasnaKategorija> UzrasneKategorije { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.TezinskaKategorija> TezinskeKategorije { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.KataKategorija> KataKategorije { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.KataKategorijaKlasa> KataKategorijaKlase { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.MecZrebanja> MeceviZrebanja { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.TurnirOrganizator> TurnirOrganizatori { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.UzrasnaKategorijaTemplate> UzrasneKategorijeTemplate { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Ekipa> Ekipe { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.EkipaTakmicar> EkipaTakmicari { get; set; } = null!;

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries<IRevizija>())
            {
                if (entry.State == EntityState.Added)
                    entry.Entity.KreiranoU = now;
                if (entry.State is EntityState.Added or EntityState.Modified)
                    entry.Entity.AzuriranjeU = now;
            }
            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.SeedData();

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Korisnik>(eb =>
            {
                eb.HasKey(k => k.Id);
                eb.Property(k => k.KorisnikIme).IsRequired().HasMaxLength(50);
                eb.HasIndex(k => k.KorisnikIme).IsUnique();
                eb.Property(k => k.LozinkaHash).IsRequired();
                eb.Property(k => k.Uloga).IsRequired();
                eb.HasOne(k => k.Klub)
                  .WithMany()
                  .HasForeignKey(k => k.KlubId)
                  .OnDelete(DeleteBehavior.SetNull);
                eb.HasIndex(k => k.KlubId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Klub>(eb =>
            {
                eb.HasKey(k => k.Id);
                eb.Property(k => k.Naziv).IsRequired().HasMaxLength(100);
                eb.Property(k => k.Grad).IsRequired().HasMaxLength(50);
                eb.Property(k => k.Drzava).IsRequired().HasMaxLength(50);
                eb.Property(k => k.Adresa).IsRequired().HasMaxLength(100);
                eb.Property(k => k.PostanskiBroj).IsRequired();
                eb.Property(k => k.Email).IsRequired().HasMaxLength(150);
                eb.Property(k => k.BrojTelefona).IsRequired().HasMaxLength(30);
                eb.Property(k => k.Trener).HasMaxLength(50);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Zreb>(eb =>
            {
                eb.HasKey(z => z.Id);
                eb.Property(z => z.NapravljenoU).IsRequired().HasColumnName("CreatedAt");
                eb.HasOne(z => z.Turnir)
                  .WithMany()
                  .HasForeignKey(z => z.TurnirId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasIndex(z => z.TurnirId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.ZrebKategorija>(eb =>
            {
                eb.HasKey(k => k.Id);
                eb.Property(k => k.Naziv).IsRequired();
                eb.HasOne(k => k.Zreb)
                  .WithMany(z => z.Kategorije)
                  .HasForeignKey(k => k.ZrebId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasIndex(k => k.ZrebId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.PrijavaZrebanja>(eb =>
            {
                eb.HasKey(p => p.Id);
                eb.HasOne(p => p.ZrebKategorija)
                  .WithMany(k => k.Prijave)
                  .HasForeignKey(p => p.ZrebKategorijaId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(p => p.Takmicar)
                  .WithMany()
                  .HasForeignKey(p => p.TakmicarId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.Property(p => p.Pozicija).IsRequired();
                eb.HasIndex(p => p.ZrebKategorijaId);
                eb.HasIndex(p => p.TakmicarId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Takmicar>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.Property(t => t.Ime).IsRequired().HasMaxLength(50);
                eb.Property(t => t.Prezime).IsRequired().HasMaxLength(50);
                eb.Property(t => t.DatumRodjenja).IsRequired();
                eb.Property(t => t.Pol).IsRequired();
                eb.Property(t => t.Tezina).HasPrecision(10, 2);
                eb.Property(t => t.Pojas).IsRequired();
                eb.Property(t => t.Obrisan).IsRequired().HasDefaultValue(false);

                eb.HasOne(t => t.Klub)
                  .WithMany(k => k.Takmicari)
                  .HasForeignKey(t => t.KlubId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasIndex(t => t.KlubId);

                eb.HasQueryFilter(t => !t.Obrisan);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Turnir>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.Property(t => t.Naziv).IsRequired().HasMaxLength(100);
                eb.Property(t => t.Opis).HasMaxLength(200);
                eb.Property(t => t.Grad).IsRequired().HasMaxLength(50);
                eb.Property(t => t.Drzava).IsRequired().HasMaxLength(50);
                eb.Property(t => t.Adresa).HasMaxLength(100);
                eb.Property(t => t.MestoOdrzavanja).IsRequired().HasMaxLength(100);
                eb.Property(t => t.DatumPocetkaPrijave).IsRequired();
                eb.Property(t => t.DatumZavrsetkaPrijave).IsRequired();
                eb.Property(t => t.DatumOdrzavanja).IsRequired();
                eb.Property(t => t.DuzinaTrajanja).IsRequired();
                eb.Property(t => t.Organizator).IsRequired().HasMaxLength(50);
                eb.Property(t => t.OrganizatorKlub).HasMaxLength(100);
                eb.Property(t => t.Email).IsRequired().HasMaxLength(50);
                eb.Property(t => t.KontaktTelefon).IsRequired().HasMaxLength(30);
                eb.Property(t => t.TipTakmicenja).IsRequired();
                eb.Property(t => t.Obrisan).IsRequired().HasDefaultValue(false);
                eb.HasOne(t => t.Sezona)
                  .WithMany()
                  .HasForeignKey(t => t.SezonaId)
                  .OnDelete(DeleteBehavior.SetNull);
                eb.HasIndex(t => t.SezonaId);

                eb.HasQueryFilter(t => !t.Obrisan);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.TurnirTakmicar>(eb =>
            {
                eb.HasKey(tt => tt.Id);
                eb.HasOne(tt => tt.Turnir)
                  .WithMany(t => t.PrijavljeniTakmicari)
                  .HasForeignKey(tt => tt.TurnirId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(tt => tt.Takmicar)
                  .WithMany()
                  .HasForeignKey(tt => tt.TakmicarId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.Property(tt => tt.TipPrijave).IsRequired();
                eb.HasIndex(tt => tt.TurnirId);
                eb.HasIndex(tt => tt.TakmicarId);
                // Brisanje kategorije u konfiguraciji sezone ne brise prijavu — zreb se vraca na automatski izbor
                eb.HasOne(tt => tt.KataKategorija)
                  .WithMany()
                  .HasForeignKey(tt => tt.KataKategorijaId)
                  .OnDelete(DeleteBehavior.SetNull);
                eb.HasOne(tt => tt.TezinskaKategorija)
                  .WithMany()
                  .HasForeignKey(tt => tt.TezinskaKategorijaId)
                  .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Sezona>(eb =>
            {
                eb.HasKey(s => s.Id);
                eb.Property(s => s.Naziv).IsRequired().HasMaxLength(50);
                eb.Property(s => s.Aktivna).IsRequired();
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.UzrasnaKategorijaTemplate>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.Property(t => t.Naziv).IsRequired().HasMaxLength(50);
                eb.Property(t => t.Disciplina).IsRequired();
                eb.Property(t => t.DozvoljeneKlase).IsRequired();
                eb.HasIndex(t => new { t.Naziv, t.Disciplina }).IsUnique();
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.UzrasnaKategorija>(eb =>
            {
                eb.HasKey(u => u.Id);
                eb.Property(u => u.Naziv).IsRequired().HasMaxLength(50);
                eb.Property(u => u.Disciplina).IsRequired();
                eb.HasOne(u => u.Sezona)
                  .WithMany(s => s.UzrasneKategorije)
                  .HasForeignKey(u => u.SezonaId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(u => u.Template)
                  .WithMany()
                  .HasForeignKey(u => u.TemplateId)
                  .OnDelete(DeleteBehavior.SetNull);
                eb.HasIndex(u => u.SezonaId);
                eb.HasIndex(u => u.TemplateId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.TezinskaKategorija>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.Property(t => t.Oznaka).IsRequired().HasMaxLength(20);
                eb.Property(t => t.Pol).IsRequired();
                eb.Property(t => t.TipTakmicenja).IsRequired();
                eb.Property(t => t.GranicaDo).HasPrecision(10, 2);
                eb.HasOne(t => t.Sezona)
                  .WithMany(s => s.TezinskeKategorije)
                  .HasForeignKey(t => t.SezonaId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(t => t.UzrasnaKategorija)
                  .WithMany()
                  .HasForeignKey(t => t.UzrasnaKategorijaId)
                  .OnDelete(DeleteBehavior.Restrict);
                eb.HasIndex(t => t.SezonaId);
                eb.HasIndex(t => t.UzrasnaKategorijaId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.KataKategorija>(eb =>
            {
                eb.HasKey(k => k.Id);
                eb.Property(k => k.Oznaka).IsRequired().HasMaxLength(50);
                eb.Property(k => k.TipTakmicenja).IsRequired();
                eb.Property(k => k.Apsolutno).IsRequired();
                eb.Property(k => k.Ekipno).IsRequired();
                eb.HasOne(k => k.Sezona)
                  .WithMany(s => s.KataKategorije)
                  .HasForeignKey(k => k.SezonaId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(k => k.UzrasnaKategorija)
                  .WithMany()
                  .HasForeignKey(k => k.UzrasnaKategorijaId)
                  .OnDelete(DeleteBehavior.Restrict);
                eb.HasIndex(k => k.SezonaId);
                eb.HasIndex(k => k.UzrasnaKategorijaId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.KataKategorijaKlasa>(eb =>
            {
                eb.HasKey(kk => kk.Id);
                eb.Property(kk => kk.Klasa).IsRequired();
                eb.HasOne(kk => kk.KataKategorija)
                  .WithMany(k => k.Klase)
                  .HasForeignKey(kk => kk.KataKategorijaId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasIndex(kk => kk.KataKategorijaId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.TurnirOrganizator>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.HasIndex(t => new { t.TurnirId, t.KorisnikId }).IsUnique();
                eb.HasOne(t => t.Turnir)
                  .WithMany()
                  .HasForeignKey(t => t.TurnirId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(t => t.Korisnik)
                  .WithMany()
                  .HasForeignKey(t => t.KorisnikId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasIndex(t => t.KorisnikId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Ekipa>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.Property(e => e.Naziv).IsRequired().HasMaxLength(100);
                eb.Property(e => e.TipPrijave).IsRequired();
                eb.Property(e => e.Pol).IsRequired();
                eb.HasOne(e => e.Klub)
                  .WithMany()
                  .HasForeignKey(e => e.KlubId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(e => e.Turnir)
                  .WithMany()
                  .HasForeignKey(e => e.TurnirId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(e => e.UzrasnaKategorija)
                  .WithMany()
                  .HasForeignKey(e => e.UzrasnaKategorijaId)
                  .OnDelete(DeleteBehavior.Restrict);
                eb.HasIndex(e => e.TurnirId);
                eb.HasIndex(e => e.KlubId);
                eb.HasIndex(e => e.UzrasnaKategorijaId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.EkipaTakmicar>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.HasIndex(e => new { e.EkipaId, e.TakmicarId }).IsUnique();
                eb.HasOne(e => e.Ekipa)
                  .WithMany(t => t.Clanovi)
                  .HasForeignKey(e => e.EkipaId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(e => e.Takmicar)
                  .WithMany()
                  .HasForeignKey(e => e.TakmicarId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasIndex(e => e.TakmicarId);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.MecZrebanja>(eb =>
            {
                eb.HasKey(m => m.Id);
                eb.HasOne(m => m.ZrebKategorija)
                  .WithMany(k => k.Mecevi)
                  .HasForeignKey(m => m.ZrebKategorijaId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(m => m.Takmicar1)
                  .WithMany()
                  .HasForeignKey(m => m.Takmicar1Id)
                  .OnDelete(DeleteBehavior.SetNull);
                eb.HasOne(m => m.Takmicar2)
                  .WithMany()
                  .HasForeignKey(m => m.Takmicar2Id)
                  .OnDelete(DeleteBehavior.SetNull);
                eb.HasOne(m => m.Pobednik)
                  .WithMany()
                  .HasForeignKey(m => m.PobednikId)
                  .OnDelete(DeleteBehavior.SetNull);
                eb.HasIndex(m => m.ZrebKategorijaId);
            });
        }
    }
}
