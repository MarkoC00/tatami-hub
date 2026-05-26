using Diplomski.Aplikacija.DTOs;
using FluentValidation;

namespace Diplomski.Aplikacija.Validacija
{
    public class TurnirValidator : AbstractValidator<TurnirDto>
    {
        public TurnirValidator()
        {
            RuleFor(t => t.Naziv).NotEmpty().MaximumLength(100);
            RuleFor(t => t.Grad).NotEmpty().MaximumLength(50);
            RuleFor(t => t.Drzava).NotEmpty().MaximumLength(50);
            RuleFor(t => t.MestoOdrzavanja).NotEmpty().MaximumLength(100);
            RuleFor(t => t.DatumZavrsetkaPrijave).GreaterThanOrEqualTo(t => t.DatumPocetkaPrijave);
            RuleFor(t => t.DuzinaTrajanja).GreaterThanOrEqualTo(1);
            RuleFor(t => t.Email).NotEmpty().MaximumLength(50).EmailAddress();
            RuleFor(t => t.KontaktTelefon).NotEmpty().MaximumLength(30);
        }
    }
}