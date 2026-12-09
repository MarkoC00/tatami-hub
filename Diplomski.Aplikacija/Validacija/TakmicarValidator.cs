using FluentValidation;
using Diplomski.Aplikacija.DTOs;

namespace Diplomski.Aplikacija.Validacija
{
    public class TakmicarValidator : AbstractValidator<TakmicarDto>
    {
        public TakmicarValidator()
        {
            RuleFor(t => t.Ime)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MinimumLength(2).WithMessage("Ime mora imati najmanje 2 slova.")
                .MaximumLength(50)
                .PocinjeSVelikimslovom("Ime")
                .SamoSlova("Ime");

            RuleFor(t => t.Prezime)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MinimumLength(2).WithMessage("Prezime mora imati najmanje 2 slova.")
                .MaximumLength(50)
                .PocinjeSVelikimslovom("Prezime")
                .SamoSlova("Prezime");

            RuleFor(t => t.DatumRodjenja)
                .LessThanOrEqualTo(DateTime.Today.AddYears(-3)).WithMessage("Takmičar mora imati najmanje 3 godine.")
                .GreaterThanOrEqualTo(DateTime.Today.AddYears(-80)).WithMessage("Unesite ispravan datum rođenja.");

            When(t => t.Tezina.HasValue, () =>
            {
                RuleFor(t => t.Tezina!.Value)
                    .GreaterThanOrEqualTo(20).WithMessage("Težina mora biti najmanje 20 kg.")
                    .LessThanOrEqualTo(200).WithMessage("Težina ne može biti veća od 200 kg.")
                    .Must(t => t == Math.Round(t, 2)).WithMessage("Težina sme imati najviše 2 decimale.");
            });
        }
    }
}
