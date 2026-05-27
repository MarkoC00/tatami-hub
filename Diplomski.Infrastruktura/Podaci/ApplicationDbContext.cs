using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Podaci
{
    // DbContext - konfiguracija Entity Framework Core i DBSets za entitete
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet-ovi za nove entitete
        public DbSet<Diplomski.Domen.Entiteti.Klub> Klubovi { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Takmicar> Takmicari { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Turnir> Turniri { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.TurnirTakmicar> TurnirTakmicari { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.Zreb> Zreb { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.ZrebKategorija> ZrebKategorija { get; set; } = null!;
        public DbSet<Diplomski.Domen.Entiteti.PrijavaZrebanja> PrijaveZrebanja { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply seed data
            modelBuilder.SeedData();

            // Konfiguracija ogranicenja i relacija
            modelBuilder.Entity<Diplomski.Domen.Entiteti.Klub>(eb =>
            {
                eb.HasKey(k => k.Id);
                eb.Property(k => k.Naziv).IsRequired().HasMaxLength(100);
                eb.Property(k => k.Grad).IsRequired().HasMaxLength(50);
                eb.Property(k => k.Drzava).IsRequired().HasMaxLength(50);
                eb.Property(k => k.Adresa).IsRequired().HasMaxLength(100);
                eb.Property(k => k.PostanskiBroj).IsRequired();
                eb.Property(k => k.Email).HasMaxLength(150);
                eb.Property(k => k.BrojTelefona).IsRequired().HasMaxLength(30);
                eb.Property(k => k.Trener).HasMaxLength(50);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Zreb>(eb =>
            {
                eb.HasKey(d => d.Id);
                eb.Property(d => d.CreatedAt).IsRequired();
                eb.HasOne(d => d.Turnir)
                  .WithMany()
                  .HasForeignKey(d => d.TurnirId)
                  .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.ZrebKategorija>(eb =>
            {
                eb.HasKey(c => c.Id);
                eb.Property(c => c.Naziv).IsRequired();
                eb.HasOne(c => c.Zreb)
                  .WithMany(d => d.Kategorije)
                  .HasForeignKey(c => c.ZrebId)
                  .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.PrijavaZrebanja>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.HasOne(e => e.ZrebKategorija)
                  .WithMany(c => c.Prijave)
                  .HasForeignKey(e => e.ZrebKategorijaId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(e => e.Takmicar)
                  .WithMany()
                  .HasForeignKey(e => e.TakmicarId)
                  .OnDelete(DeleteBehavior.Cascade);
                eb.Property(e => e.Pozicija).IsRequired();
            });

            modelBuilder.Entity<Diplomski.Domen.Entiteti.Takmicar>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.Property(t => t.Ime).IsRequired().HasMaxLength(50);
                eb.Property(t => t.Prezime).IsRequired().HasMaxLength(50);
                eb.Property(t => t.DatumRodjenja).IsRequired();
                eb.Property(t => t.Pol).IsRequired();
                eb.Property(t => t.Tezina).HasPrecision(10, 2).IsRequired();
                eb.Property(t => t.Pojas).IsRequired();

                eb.HasOne(t => t.Klub)
                  .WithMany(k => k.Takmicari)
                  .HasForeignKey(t => t.KlubId)
                  .OnDelete(DeleteBehavior.Cascade);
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
            });
        }
    }
}