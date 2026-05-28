using Diplomski.Aplikacija.DTOs;
using FluentValidation;

namespace Diplomski.Aplikacija.Validacija
{
    public class TurnirValidator : AbstractValidator<TurnirDto>
    {
        private const string RegexVelikoSlovo = @"^[A-ZŠĐČĆŽ]";
        private const string RegexSamoSlova = @"^[A-Za-zŠĐČĆŽšđčćž\s\-]+$";
        private const string RegexTelefon = @"^[+0][0-9\s\-\/\(\)]{5,}$";

        public TurnirValidator()
        {
            RuleFor(t => t.Naziv)
                .NotEmpty().WithMessage("Naziv je obavezan.")
                .MinimumLength(3).WithMessage("Naziv mora imati najmanje 3 karaktera.")
                .MaximumLength(100)
                .Matches(RegexVelikoSlovo).WithMessage("Naziv mora počinjati velikim slovom.");

            RuleFor(t => t.Grad)
                .NotEmpty().WithMessage("Grad je obavezan.")
                .MaximumLength(50)
                .Matches(RegexVelikoSlovo).WithMessage("Grad mora počinjati velikim slovom.")
                .Matches(RegexSamoSlova).WithMessage("Grad sme sadržati samo slova.");

            RuleFor(t => t.Drzava)
                .NotEmpty().WithMessage("Država je obavezna.")
                .MaximumLength(50)
                .Matches(RegexVelikoSlovo).WithMessage("Država mora počinjati velikim slovom.")
                .Matches(RegexSamoSlova).WithMessage("Država sme sadržati samo slova.");

            RuleFor(t => t.MestoOdrzavanja)
                .NotEmpty().WithMessage("Mesto održavanja je obavezno.")
                .MaximumLength(100);

            RuleFor(t => t.DatumOdrzavanja)
                .GreaterThan(DateTime.Today).WithMessage("Datum održavanja mora biti u budućnosti.");

            RuleFor(t => t.DatumPocetkaPrijave)
                .LessThan(t => t.DatumZavrsetkaPrijave).WithMessage("Početak prijava mora biti pre kraja prijava.")
                .LessThan(t => t.DatumOdrzavanja).WithMessage("Početak prijava mora biti pre datuma održavanja.");

            RuleFor(t => t.DatumZavrsetkaPrijave)
                .GreaterThan(t => t.DatumPocetkaPrijave).WithMessage("Kraj prijava mora biti nakon početka prijava.")
                .LessThan(t => t.DatumOdrzavanja).WithMessage("Kraj prijava mora biti pre datuma održavanja.");

            RuleFor(t => t.DuzinaTrajanja)
                .GreaterThanOrEqualTo(1).WithMessage("Trajanje mora biti najmanje 1 dan.");

            RuleFor(t => t.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .MaximumLength(50)
                .EmailAddress().WithMessage("Unesite ispravan email.");

            RuleFor(t => t.KontaktTelefon)
                .NotEmpty().WithMessage("Kontakt telefon je obavezan.")
                .MaximumLength(30)
                .Matches(RegexTelefon).WithMessage("Unesite ispravan broj telefona (npr. +381 11 123-4567).");

            RuleFor(t => t.KontenzacijaPojedinacne)
                .GreaterThanOrEqualTo(0).WithMessage("Kotizacija za pojedinačne kategorije ne može biti negativna.");

            RuleFor(t => t.KontenzacijaEkipne)
                .GreaterThanOrEqualTo(0).WithMessage("Kotizacija za ekipne kategorije ne može biti negativna.");
        }
    }
}
