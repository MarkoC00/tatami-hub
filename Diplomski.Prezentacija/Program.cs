using Diplomski.Aplikacija.DTOs;
// AutoMapper uklonjen - koristi se manualno mapiranje navedeno ispod
using Diplomski.Aplikacija.Validacija;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Infrastruktura.Podaci;
using Diplomski.Infrastruktura.Repos;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
// AutoMapper uklonjen
using Diplomski.Prezentacija.Mapiranje;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Dodavanje Swagger/OpenAPI za testiranje minimalnog API-ja
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Konfiguracija konekcije za LocalDB - promeniti po potrebi
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=DiplomskiDemoDb;Trusted_Connection=True;MultipleActiveResultSets=true";

// Dodavanje servisa: DbContext, FluentValidation, repozitorijum
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IStudentRepozitorijum, StudentRepozitorijum>();
builder.Services.AddValidatorsFromAssemblyContaining<StudentValidator>();

var app = builder.Build();

// Omoguci Swagger UI u development i za testiranje lokalno
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Diplomski API v1");
        options.RoutePrefix = string.Empty; // Swagger na root-u aplikacije
    });
}

// Minimalni API endpointi za entitet Student - imena varijabli i komentari na srpskom
// Koristimo manuelne mape iz klase Mapiranja

app.MapGet("/studenti", async (IStudentRepozitorijum repozitorijum) =>
{
    var studenti = await repozitorijum.DajSveAsync();
    // Mapiranje liste entiteta u listu DTO-ova
    var dto = studenti.Select(s => Mapiranja.StudentEntitetUDto(s));
    return Results.Ok(dto);
});

app.MapGet("/studenti/{id:int}", async (int id, IStudentRepozitorijum repozitorijum) =>
{
    var student = await repozitorijum.DajPoIdAsync(id);
    if (student == null) return Results.NotFound();
    var dto = Mapiranja.StudentEntitetUDto(student);
    return Results.Ok(dto);
});

app.MapPost("/studenti", async (StudentDto dto, IStudentRepozitorijum repozitorijum, IValidator<StudentDto> validator) =>
{
    var validacija = await validator.ValidateAsync(dto);
    if (!validacija.IsValid) return Results.BadRequest(validacija.Errors.Select(e => e.ErrorMessage));

    // Manualno mapiranje DTO -> entitet
    var entitet = Mapiranja.StudentDtoUEntitet(dto);
    await repozitorijum.DodajAsync(entitet);
    await repozitorijum.SnimiPromeneAsync();
    return Results.Created($"/studenti/{entitet.Id}", Mapiranja.StudentEntitetUDto(entitet));
});

app.Run();
