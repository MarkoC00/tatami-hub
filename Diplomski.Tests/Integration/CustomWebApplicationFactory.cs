using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Tests.Integration
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing ApplicationDbContext registration
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add ApplicationDbContext using InMemory for testing
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb_InMemory");
                });

                // Build the service provider and create a scope to seed data
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();

                // Seed minimal data
                if (!db.Klubovi.Any())
                {
                    db.Klubovi.Add(new Klub { Naziv = "TestKlub", Grad = "TestGrad", Drzava = "TestDrzava", Adresa = "TestAdresa", PostanskiBroj = 11000, BrojTelefona = "123", Email = "test@k.rs" });
                    db.SaveChanges();
                }
            });
        }
    }
}
