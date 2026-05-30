using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Aplikacija.Servisi;

namespace Diplomski.Prezentacija
{
    public class ZrebRadnikServis : BackgroundService
    {
        private readonly ZrebKanalServis _kanal;
        private readonly IServiceScopeFactory _opsegFactory;
        private readonly ILogger<ZrebRadnikServis> _log;

        public ZrebRadnikServis(ZrebKanalServis kanal, IServiceScopeFactory opsegFactory, ILogger<ZrebRadnikServis> log)
        {
            _kanal = kanal;
            _opsegFactory = opsegFactory;
            _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _log.LogInformation("Zreb radnik servis pokrenut");

            await foreach (var zahtev in _kanal.Citac.ReadAllAsync(stoppingToken))
            {
                _kanal.AzurirajZadatak(zahtev.ZadatakId, z => z.Status = "u_toku");
                _log.LogInformation("Obrada zreb zahteva {ZadatakId} za turnir {TurnirId}", zahtev.ZadatakId, zahtev.TurnirId);

                try
                {
                    using var opseg = _opsegFactory.CreateScope();
                    var zrebServis = opseg.ServiceProvider.GetRequiredService<ITurnirServisZrebanja>();
                    var rezultat = await zrebServis.NapraviZrebAsync(zahtev.TurnirId);

                    _kanal.AzurirajZadatak(zahtev.ZadatakId, z =>
                    {
                        z.Status = "zavrsen";
                        z.Rezultat = rezultat;
                        z.ZavrsennU = DateTime.UtcNow;
                    });

                    _log.LogInformation("Zreb zadatak {ZadatakId} uspesno zavrsen", zahtev.ZadatakId);
                }
                catch (Exception ex)
                {
                    _kanal.AzurirajZadatak(zahtev.ZadatakId, z =>
                    {
                        z.Status = "greska";
                        z.Greska = ex.Message;
                        z.ZavrsennU = DateTime.UtcNow;
                    });

                    _log.LogError(ex, "Zreb zadatak {ZadatakId} neuspeo", zahtev.ZadatakId);
                }
            }
        }
    }
}
