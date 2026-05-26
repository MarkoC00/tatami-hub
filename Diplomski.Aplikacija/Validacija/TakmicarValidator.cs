using FluentValidation;
using Diplomski.Aplikacija.DTOs;
using System;

namespace Diplomski.Aplikacija.Validacija
{
    public class TakmicarValidator : AbstractValidator<TakmicarDto>
    {
        public TakmicarValidator()
        {
            RuleFor(t => t.Ime).NotEmpty().MaximumLength(50);
            RuleFor(t => t.Prezime).NotEmpty().MaximumLength(50);
            RuleFor(t => t.DatumRodjenja).LessThanOrEqualTo(DateTime.Today);
            RuleFor(t => t.Tezina).GreaterThan(0);
        }
    }
}