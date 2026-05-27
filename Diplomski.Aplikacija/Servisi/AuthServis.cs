using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Diplomski.Aplikacija.DTOs;
using Diplomski.Aplikacija.Interfejsi;
using Diplomski.Domen.Entiteti;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Diplomski.Aplikacija.Servisi
{
    public class AuthServis : IAuthServis
    {
        private readonly IKorisnikRepozitorijum _korisnikRepozitorijum;
        private readonly IKlubRepozitorijum _klubRepozitorijum;
        private readonly IConfiguration _konfiguracija;

        public AuthServis(IKorisnikRepozitorijum korisnikRepozitorijum, IKlubRepozitorijum klubRepozitorijum, IConfiguration konfiguracija)
        {
            _korisnikRepozitorijum = korisnikRepozitorijum;
            _klubRepozitorijum = klubRepozitorijum;
            _konfiguracija = konfiguracija;
        }

        public async Task<TokenOdgovorDto?> RegistrujAsync(RegistracijaDto dto)
        {
            if (await _korisnikRepozitorijum.PostojiKorisnikImeAsync(dto.KorisnikIme))
                return null;

            var klub = new Klub
            {
                Naziv = dto.KlubNaziv,
                Grad = dto.Grad,
                Drzava = dto.Drzava,
                Adresa = dto.Adresa,
                PostanskiBroj = dto.PostanskiBroj,
                BrojTelefona = dto.BrojTelefona,
                Email = dto.Email,
                Trener = dto.Trener
            };

            await _klubRepozitorijum.DodajAsync(klub);
            await _klubRepozitorijum.SnimiPromeneAsync();

            var korisnik = new Korisnik
            {
                KorisnikIme = dto.KorisnikIme,
                LozinkaHash = BCrypt.Net.BCrypt.HashPassword(dto.Lozinka),
                Uloga = Uloga.Klub,
                KlubId = klub.Id
            };

            await _korisnikRepozitorijum.DodajAsync(korisnik);
            await _korisnikRepozitorijum.SnimiPromeneAsync();

            return new TokenOdgovorDto
            {
                Token = GenerisiToken(korisnik),
                KorisnikIme = korisnik.KorisnikIme,
                Uloga = korisnik.Uloga.ToString(),
                KlubId = korisnik.KlubId
            };
        }

        public async Task<TokenOdgovorDto?> PrijaviAsync(PrijavaDto dto)
        {
            var korisnik = await _korisnikRepozitorijum.DajPoKorisnikImenuAsync(dto.KorisnikIme);
            if (korisnik == null || !BCrypt.Net.BCrypt.Verify(dto.Lozinka, korisnik.LozinkaHash))
                return null;

            return new TokenOdgovorDto
            {
                Token = GenerisiToken(korisnik),
                KorisnikIme = korisnik.KorisnikIme,
                Uloga = korisnik.Uloga.ToString(),
                KlubId = korisnik.KlubId
            };
        }

        private string GenerisiToken(Korisnik korisnik)
        {
            var kljuc = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_konfiguracija["Jwt:Kljuc"]!));
            var potpisivanje = new SigningCredentials(kljuc, SecurityAlgorithms.HmacSha256);

            var zahtevi = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, korisnik.Id.ToString()),
                new Claim(ClaimTypes.Name, korisnik.KorisnikIme),
                new Claim(ClaimTypes.Role, korisnik.Uloga.ToString())
            };

            if (korisnik.KlubId.HasValue)
                zahtevi.Add(new Claim("KlubId", korisnik.KlubId.Value.ToString()));

            var trajanje = int.Parse(_konfiguracija["Jwt:TrajanjeMinuta"] ?? "60");

            var token = new JwtSecurityToken(
                issuer: _konfiguracija["Jwt:Izdavac"],
                audience: _konfiguracija["Jwt:Primalac"],
                claims: zahtevi,
                expires: DateTime.UtcNow.AddMinutes(trajanje),
                signingCredentials: potpisivanje
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
