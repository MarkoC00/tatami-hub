using FluentValidation;
using Diplomski.Aplikacija.DTOs;

namespace Diplomski.Aplikacija.Validacija
{
    public class RegistracijaValidator : AbstractValidator<RegistracijaDto>
    {
        public RegistracijaValidator()
        {
            RuleFor(r => r.KorisnikIme)
                .NotEmpty().WithMessage("Korisničko ime je obavezno.")
                .MinimumLength(3).WithMessage("Korisničko ime mora imati najmanje 3 karaktera.")
                .MaximumLength(50);

            RuleFor(r => r.Lozinka)
                .NotEmpty().WithMessage("Lozinka je obavezna.")
                .MinimumLength(8).WithMessage("Lozinka mora imati najmanje 8 karaktera.")
                .Matches(@"[0-9]").WithMessage("Lozinka mora sadržati bar jedan broj.");
        }
    }
}
