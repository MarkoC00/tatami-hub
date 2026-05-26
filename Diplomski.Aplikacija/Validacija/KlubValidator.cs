using FluentValidation;
using Diplomski.Aplikacija.DTOs;

namespace Diplomski.Aplikacija.Validacija
{
    public class KlubValidator : AbstractValidator<KlubDto>
    {
        public KlubValidator()
        {
            RuleFor(k => k.Naziv).NotEmpty().MaximumLength(100);
            RuleFor(k => k.Grad).NotEmpty().MaximumLength(50);
            RuleFor(k => k.Drzava).NotEmpty().MaximumLength(50);
            RuleFor(k => k.Adresa).NotEmpty().MaximumLength(100);
            RuleFor(k => k.PostanskiBroj).GreaterThan(0);
            RuleFor(k => k.BrojTelefona).NotEmpty().MaximumLength(30);
            RuleFor(k => k.Email).MaximumLength(150).EmailAddress().When(k => !string.IsNullOrWhiteSpace(k.Email));
            RuleFor(k => k.Trener).MaximumLength(50).When(k => !string.IsNullOrWhiteSpace(k.Trener));
        }
    }
}