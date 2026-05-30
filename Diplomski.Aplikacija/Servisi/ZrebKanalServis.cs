using Diplomski.Aplikacija.DTOs;
using System.Collections.Concurrent;
using System.Threading.Channels;

namespace Diplomski.Aplikacija.Servisi
{
    public record ZrebZahtev(int TurnirId, string ZadatakId);

    public class ZrebZadatak
    {
        public string Id { get; init; } = null!;
        public int TurnirId { get; init; }
        public string Status { get; set; } = "na_cekanju";
        public RezultatiZrebaDto? Rezultat { get; set; }
        public string? Greska { get; set; }
        public DateTime KreiranoU { get; init; } = DateTime.UtcNow;
        public DateTime? ZavrsennU { get; set; }
    }

    public class ZrebKanalServis
    {
        private readonly Channel<ZrebZahtev> _kanal = Channel.CreateBounded<ZrebZahtev>(
            new BoundedChannelOptions(50) { FullMode = BoundedChannelFullMode.Wait });

        private readonly ConcurrentDictionary<string, ZrebZadatak> _zadaci = new();

        public ChannelReader<ZrebZahtev> Citac => _kanal.Reader;

        public async Task<ZrebZadatak> DodajZahtevAsync(int turnirId, CancellationToken ct = default)
        {
            var zadatak = new ZrebZadatak
            {
                Id = Guid.NewGuid().ToString("N")[..12],
                TurnirId = turnirId
            };
            _zadaci[zadatak.Id] = zadatak;
            await _kanal.Writer.WriteAsync(new ZrebZahtev(turnirId, zadatak.Id), ct);
            return zadatak;
        }

        public ZrebZadatak? DajZadatak(string zadatakId)
            => _zadaci.GetValueOrDefault(zadatakId);

        public void AzurirajZadatak(string zadatakId, Action<ZrebZadatak> azuriranje)
        {
            if (_zadaci.TryGetValue(zadatakId, out var z))
                azuriranje(z);
        }
    }
}
