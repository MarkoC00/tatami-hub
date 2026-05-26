using Diplomski.Aplikacija.DTOs;
using Diplomski.Domen.Entiteti;

namespace Diplomski.Prezentacija.Mapiranje
{
    // Ova klasa sadrzi manuelne funkcije za mapiranje izmedju entiteta i DTO-a
    // Svi maperi su tu kako bi prezentacioni sloj bio izolovan i cist
    public static class Mapiranja
    {
        // Mapira Student entitet u StudentDto
        public static StudentDto StudentEntitetUDto(Student s)
        {
            return new StudentDto
            {
                Id = s.Id,
                Ime = s.Ime,
                Prezime = s.Prezime,
                BrojIndeksa = s.BrojIndeksa
            };
        }

        // Mapira StudentDto u Student entitet
        public static Student StudentDtoUEntitet(StudentDto d)
        {
            return new Student
            {
                Id = d.Id,
                Ime = d.Ime,
                Prezime = d.Prezime,
                BrojIndeksa = d.BrojIndeksa
            };
        }
    }
}
