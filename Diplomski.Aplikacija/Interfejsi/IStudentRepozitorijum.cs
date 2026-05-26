using Diplomski.Domen.Entiteti;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Aplikacija.Interfejsi
{
    // Interfejs repozitorijuma - apstrakcija pristupa podacima za entitet Student
    public interface IStudentRepozitorijum
    {
        Task<IEnumerable<Student>> DajSveAsync();
        Task<Student?> DajPoIdAsync(int id);
        Task DodajAsync(Student student);
        Task SnimiPromeneAsync();
    }
}