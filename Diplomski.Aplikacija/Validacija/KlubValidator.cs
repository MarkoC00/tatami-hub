using FluentValidation;
using Diplomski.Aplikacija.DTOs;

namespace Diplomski.Aplikacija.Validacija
{
    public class KlubValidator : AbstractValidator<KlubDto>
    {
        private const string RegexVelikoSlovo = @"^[A-ZŠĐČĆŽ]";
        private const string RegexSamoSlova = @"^[A-Za-zŠĐČĆŽšđčćž\s\-]+$";
        private const string RegexTelefon = @"^[+0][0-9\s\-\/\(\)]{5,}$";

        public KlubValidator()
        {
            RuleFor(k => k.Naziv)
                .NotEmpty().WithMessage("Naziv je obavezan.")
                .MinimumLength(3).WithMessage("Naziv mora imati najmanje 3 karaktera.")
                .MaximumLength(100)
                .Matches(RegexVelikoSlovo).WithMessage("Naziv mora počinjati velikim slovom.");

            RuleFor(k => k.Grad)
                .NotEmpty().WithMessage("Grad je obavezan.")
                .MaximumLength(50)
                .Matches(RegexVelikoSlovo).WithMessage("Grad mora počinjati velikim slovom.")
                .Matches(RegexSamoSlova).WithMessage("Grad sme sadržati samo slova.");

            RuleFor(k => k.Drzava)
                .NotEmpty().WithMessage("Država je obavezna.")
                .MaximumLength(50)
                .Matches(RegexVelikoSlovo).WithMessage("Država mora počinjati velikim slovom.")
                .Matches(RegexSamoSlova).WithMessage("Država sme sadržati samo slova.");

            RuleFor(k => k.Adresa)
                .NotEmpty().WithMessage("Adresa je obavezna.")
                .MaximumLength(100);

            RuleFor(k => k.PostanskiBroj)
                .InclusiveBetween(1000, 99999).WithMessage("Poštanski broj mora biti između 1000 i 99999.");

            RuleFor(k => k.BrojTelefona)
                .NotEmpty().WithMessage("Broj telefona je obavezan.")
                .MaximumLength(30)
                .Matches(RegexTelefon).WithMessage("Unesite ispravan broj telefona (npr. +381 11 123-4567).");

            RuleFor(k => k.Email)
                .MaximumLength(150)
                .EmailAddress().WithMessage("Unesite ispravan email.")
                .When(k => !string.IsNullOrWhiteSpace(k.Email));

            RuleFor(k => k.Trener)
                .MaximumLength(50)
                .Matches(RegexVelikoSlovo).WithMessage("Ime trenera mora počinjati velikim slovom.")
                .Matches(RegexSamoSlova).WithMessage("Ime trenera sme sadržati samo slova.")
                .When(k => !string.IsNullOrWhiteSpace(k.Trener));
        }
    }
}
