using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Microsoft.Extensions.Logging;

namespace Diplomski.Aplikacija.Servisi
{
    // Ekipa = tim od tacno 3 takmicara.
    // Kata: dozvoljeno meso (3M, 3Z, 2M1Z, 2Z1M). Pol ekipe = vecinski pol.
    // Kumite: svi clanovi istog pola. Pol bira pozivalac (admin/klub).
    // Svi clanovi moraju biti iz iste uzrasne kategorije (prema GodisteMin/Max sezone).
    public class EkipaServis : IEkipaServis
    {
        private readonly IEkipaRepozitorijum _repo;
        private readonly ITurnirRepozitorijum _turnirRepo;
        private readonly ISezonaRepozitorijum _sezonaRepo;
        private readonly ILogger<EkipaServis> _log;

        public EkipaServis(IEkipaRepozitorijum repo, ITurnirRepozitorijum turnirRepo, ISezonaRepozitorijum sezonaRepo, ILogger<EkipaServis> log)
        {
            _repo = repo;
            _turnirRepo = turnirRepo;
            _sezonaRepo = sezonaRepo;
            _log = log;
        }

        public async Task<IEnumerable<EkipaDto>> DajZaTurnirAsync(int turnirId)
        {
            var ekipe = await _repo.DajZaTurnirAsync(turnirId);
            return ekipe.Select(MapDto).ToList();
        }

        public async Task<EkipaDto?> DajPoIdAsync(int ekipaId)
        {
            var e = await _repo.DajPoIdAsync(ekipaId);
            return e == null ? null : MapDto(e);
        }

        public async Task<(EkipaDto? ekipa, string? greska)> KreirajAsync(int turnirId, int klubId, TipPrijave tip, EkipaKreiranjeDto dto)
        {
            if (tip != TipPrijave.EkipnoKate && tip != TipPrijave.EkipnoBorbe)
                return (null, "TipPrijave mora biti EkipnoKate ili EkipnoBorbe.");

            var turnir = await _turnirRepo.DajPoIdAsync(turnirId);
            if (turnir == null) return (null, "Turnir ne postoji.");
            if (turnir.Status != StatusTurnira.Aktivan)
                return (null, "Prijava je moguca samo za aktivne turnire.");

            var (izvedenPol, greska) = await ValidirajAsync(turnirId, klubId, tip, dto, ignoriraniEkipaId: null);
            if (greska != null) return (null, greska);

            var ekipa = new Ekipa
            {
                Naziv = dto.Naziv.Trim(),
                KlubId = klubId,
                TurnirId = turnirId,
                TipPrijave = tip,
                Pol = izvedenPol!.Value,
                UzrasnaKategorijaId = dto.UzrasnaKategorijaId,
                Clanovi = dto.TakmicarIds.Select(id => new EkipaTakmicar { TakmicarId = id }).ToList()
            };

            await _repo.DodajAsync(ekipa);
            await _repo.SnimiPromeneAsync();
            _log.LogInformation("Kreirana ekipa {EkipaId} ({Tip}) za turnir {TurnirId}", ekipa.Id, tip, turnirId);
            return (await DajPoIdAsync(ekipa.Id), null);
        }

        public async Task<(EkipaDto? ekipa, string? greska)> AzurirajAsync(int ekipaId, int? ogranicenjeKlubId, EkipaKreiranjeDto dto)
        {
            var ekipa = await _repo.DajPoIdAsync(ekipaId);
            if (ekipa == null) return (null, "Ekipa ne postoji.");
            if (ogranicenjeKlubId != null && ekipa.KlubId != ogranicenjeKlubId)
                return (null, "Nemate dozvolu za ovu ekipu.");

            var (izvedenPol, greska) = await ValidirajAsync(ekipa.TurnirId, ekipa.KlubId, ekipa.TipPrijave, dto, ekipaId);
            if (greska != null) return (null, greska);

            ekipa.Naziv = dto.Naziv.Trim();
            ekipa.UzrasnaKategorijaId = dto.UzrasnaKategorijaId;
            ekipa.Pol = izvedenPol!.Value;
            await _repo.ZameniClanoveAsync(ekipaId, dto.TakmicarIds);
            await _repo.SnimiPromeneAsync();
            return (await DajPoIdAsync(ekipa.Id), null);
        }

        public async Task<bool> ObrisiAsync(int ekipaId, int? ogranicenjeKlubId)
        {
            var ekipa = await _repo.DajPoIdAsync(ekipaId);
            if (ekipa == null) return false;
            if (ogranicenjeKlubId != null && ekipa.KlubId != ogranicenjeKlubId) return false;
            await _repo.ObrisiAsync(ekipaId);
            await _repo.SnimiPromeneAsync();
            return true;
        }

        private async Task<(Pol? izvedenPol, string? greska)> ValidirajAsync(int turnirId, int klubId, TipPrijave tip, EkipaKreiranjeDto dto, int? ignoriraniEkipaId)
        {
            if (string.IsNullOrWhiteSpace(dto.Naziv)) return (null, "Naziv ekipe je obavezan.");
            if (dto.TakmicarIds == null || dto.TakmicarIds.Count != 3)
                return (null, "Ekipa mora imati tacno 3 clana.");
            if (dto.TakmicarIds.Distinct().Count() != 3)
                return (null, "Clanovi ekipe moraju biti razliciti takmicari.");

            var takmicari = await _repo.DajTakmicarePoIdsAsync(dto.TakmicarIds);
            if (takmicari.Count != 3) return (null, "Jedan ili vise takmicara ne postoji.");
            if (takmicari.Any(t => t.KlubId != klubId))
                return (null, "Svi clanovi moraju biti iz istog kluba kao i ekipa.");

            var turnir = await _turnirRepo.DajPoIdAsync(turnirId);
            if (turnir == null) return (null, "Turnir ne postoji.");

            Sezona? sezona;
            if (turnir.SezonaId != null)
                sezona = await _sezonaRepo.DajSaKonfiguracijomAsync(turnir.SezonaId.Value);
            else
            {
                var aktivna = await _sezonaRepo.DajAktivnuAsync();
                sezona = aktivna == null ? null : await _sezonaRepo.DajSaKonfiguracijomAsync(aktivna.Id);
            }
            if (sezona == null) return (null, "Sezona za turnir nije pronadjena.");

            var disciplina = tip == TipPrijave.EkipnoKate ? Disciplina.Kate : Disciplina.Borbe;
            var uzrast = sezona.UzrasneKategorije?.FirstOrDefault(u => u.Id == dto.UzrasnaKategorijaId && u.Disciplina == disciplina);
            if (uzrast == null) return (null, "Uzrasna kategorija ne pripada sezoni turnira ili je pogresna disciplina.");

            foreach (var t in takmicari)
            {
                var god = t.DatumRodjenja.Year;
                bool minOk = uzrast.GodisteMin == null || god >= uzrast.GodisteMin;
                bool maxOk = uzrast.GodisteMax == null || god <= uzrast.GodisteMax;
                if (!minOk || !maxOk)
                    return (null, $"{t.Ime} {t.Prezime} ne pripada uzrasnoj kategoriji {uzrast.Naziv}.");
            }

            int brM = takmicari.Count(t => t.Pol == Pol.muski);
            int brZ = 3 - brM;
            Pol izvedenPol;
            if (tip == TipPrijave.EkipnoKate)
            {
                if (brM == 3 || brZ == 3) izvedenPol = brM == 3 ? Pol.muski : Pol.zenski;
                else if (brM == 2) izvedenPol = Pol.muski;
                else if (brZ == 2) izvedenPol = Pol.zenski;
                else return (null, "Nedozvoljena polna kombinacija za kata ekipu.");
            }
            else
            {
                if (dto.Pol == null) return (null, "Pol ekipe je obavezan za kumite.");
                if (takmicari.Any(t => t.Pol != dto.Pol))
                    return (null, "Svi clanovi kumite ekipe moraju biti istog pola.");
                izvedenPol = dto.Pol.Value;
            }

            var konflikt = await _repo.PostojiKonfliktAsync(turnirId, tip, dto.TakmicarIds, ignoriraniEkipaId);
            if (konflikt)
                return (null, "Bar jedan clan vec je u drugoj ekipi istog tipa na ovom turniru.");

            return (izvedenPol, null);
        }

        private static EkipaDto MapDto(Ekipa e) => new()
        {
            Id = e.Id,
            Naziv = e.Naziv,
            KlubId = e.KlubId,
            KlubNaziv = e.Klub?.Naziv,
            TurnirId = e.TurnirId,
            TipPrijave = e.TipPrijave,
            Pol = e.Pol,
            UzrasnaKategorijaId = e.UzrasnaKategorijaId,
            UzrasnaKategorijaNaziv = e.UzrasnaKategorija?.Naziv,
            Clanovi = (e.Clanovi ?? Enumerable.Empty<EkipaTakmicar>())
                .Where(c => c.Takmicar != null)
                .Select(c => new EkipaClanDto
                {
                    TakmicarId = c.TakmicarId,
                    Ime = c.Takmicar!.Ime,
                    Prezime = c.Takmicar.Prezime,
                    Pol = c.Takmicar.Pol
                }).ToList()
        };
    }
}
