using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Diplomski.Infrastruktura.Podaci;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Diplomski.Infrastruktura.Repos
{
    // Implementacija repozitorijuma koristeci EF Core - ovo je infrastrukturni sloj
    public class StudentRepozitorijum : IStudentRepozitorijum
    {
        private readonly ApplicationDbContext _dbContext;

        public StudentRepozitorijum(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task DodajAsync(Student student)
        {
            await _dbContext.Studenti.AddAsync(student);
        }

        public async Task<Student?> DajPoIdAsync(int id)
        {
            return await _dbContext.Studenti.FindAsync(id);
        }

        public async Task<IEnumerable<Student>> DajSveAsync()
        {
            return await _dbContext.Studenti.ToListAsync();
        }

        public async Task SnimiPromeneAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}