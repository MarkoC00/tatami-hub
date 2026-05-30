using FluentValidation;
using Diplomski.Aplikacija.DTOs;

namespace Diplomski.Aplikacija.Validacija
{
    public class KlubValidator : AbstractValidator<KlubDto>
    {
        private const string RegexTelefon = @"^(\+381|0)\d{8,9}$";

        public KlubValidator()
        {
            RuleFor(k => k.Naziv)
                .NotEmpty().WithMessage("Naziv je obavezan.")
                .MinimumLength(3).WithMessage("Naziv mora imati najmanje 3 karaktera.")
                .MaximumLength(100)
                .PocinjeSVelikimslovom("Naziv");

            RuleFor(k => k.Grad)
                .NotEmpty().WithMessage("Grad je obavezan.")
                .MaximumLength(50)
                .PocinjeSVelikimslovom("Grad")
                .SamoSlova("Grad");

            RuleFor(k => k.Drzava)
                .NotEmpty().WithMessage("Država je obavezna.")
                .MaximumLength(50)
                .PocinjeSVelikimslovom("Država")
                .SamoSlova("Država");

            RuleFor(k => k.Adresa)
                .NotEmpty().WithMessage("Adresa je obavezna.")
                .MaximumLength(100);

            RuleFor(k => k.PostanskiBroj)
                .InclusiveBetween(1000, 99999).WithMessage("Poštanski broj mora biti između 1000 i 99999.");

            RuleFor(k => k.BrojTelefona)
                .NotEmpty().WithMessage("Broj telefona je obavezan.")
                .MaximumLength(30)
                .Matches(RegexTelefon).WithMessage("Format: +381XXXXXXXX ili 0XXXXXXXX (8–9 cifara posle prefiksa).");

            RuleFor(k => k.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .MaximumLength(150)
                .EmailAddress().WithMessage("Unesite ispravan email.");

            RuleFor(k => k.Trener)
                .MaximumLength(50)
                .PocinjeSVelikimslovom("Ime trenera")
                .SamoSlova("Ime trenera")
                .When(k => !string.IsNullOrWhiteSpace(k.Trener));
        }
    }
}
