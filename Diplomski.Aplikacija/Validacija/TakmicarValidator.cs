using FluentValidation;
using Diplomski.Aplikacija.DTOs;

namespace Diplomski.Aplikacija.Validacija
{
    public class TakmicarValidator : AbstractValidator<TakmicarDto>
    {
        private const string RegexVelikoSlovo = @"^[A-ZŠĐČĆŽ]";
        private const string RegexSamoSlova = @"^[A-Za-zŠĐČĆŽšđčćž\s\-]+$";

        public TakmicarValidator()
        {
            RuleFor(t => t.Ime)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MinimumLength(2).WithMessage("Ime mora imati najmanje 2 slova.")
                .MaximumLength(50)
                .Matches(RegexVelikoSlovo).WithMessage("Ime mora počinjati velikim slovom.")
                .Matches(RegexSamoSlova).WithMessage("Ime sme sadržati samo slova, razmake i crte.");

            RuleFor(t => t.Prezime)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MinimumLength(2).WithMessage("Prezime mora imati najmanje 2 slova.")
                .MaximumLength(50)
                .Matches(RegexVelikoSlovo).WithMessage("Prezime mora počinjati velikim slovom.")
                .Matches(RegexSamoSlova).WithMessage("Prezime sme sadržati samo slova, razmake i crte.");

            RuleFor(t => t.DatumRodjenja)
                .LessThanOrEqualTo(DateTime.Today.AddYears(-5)).WithMessage("Takmičar mora imati najmanje 5 godina.")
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
