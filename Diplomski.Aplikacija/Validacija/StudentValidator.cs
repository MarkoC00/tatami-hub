using FluentValidation;
using Diplomski.Aplikacija.DTOs;

namespace Diplomski.Aplikacija.Validacija
{
    // Validator za StudentDto koristeci FluentValidation - ide u aplikacioni sloj
    public class StudentValidator : AbstractValidator<StudentDto>
    {
        public StudentValidator()
        {
            RuleFor(s => s.Ime).NotEmpty().WithMessage("Ime je obavezno");
            RuleFor(s => s.Prezime).NotEmpty().WithMessage("Prezime je obavezno");
            RuleFor(s => s.BrojIndeksa).NotEmpty().WithMessage("Broj indeksa je obavezan").MinimumLength(3);
        }
    }
}