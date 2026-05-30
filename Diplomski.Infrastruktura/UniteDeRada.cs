using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Infrastruktura.Podaci;

namespace Diplomski.Infrastruktura
{
    public class UniteDeRada : IUniteDeRada
    {
        private readonly ApplicationDbContext _baza;

        public UniteDeRada(ApplicationDbContext baza)
        {
            _baza = baza;
        }

        public async Task IzvrsiUTransakcijiAsync(Func<Task> operacija)
        {
            var provider = _baza.Database.ProviderName ?? "";
            if (provider.Contains("InMemory", StringComparison.OrdinalIgnoreCase))
            {
                await operacija();
                return;
            }

            await using var tx = await _baza.Database.BeginTransactionAsync();
            try
            {
                await operacija();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}
