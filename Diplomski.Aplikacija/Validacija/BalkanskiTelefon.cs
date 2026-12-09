using System.Text.RegularExpressions;

namespace Diplomski.Aplikacija.Validacija
{
    /// <summary>
    /// Provera broja telefona za balkanske države — ista pravila kao na frontendu
    /// (diplomski-frontend/src/app/core/validators/telefon.validator.ts).
    /// Prihvata broj sa pozivnim (+381… / 00381…) ili bez njega (0 + 8–9 cifara);
    /// razmaci i znakovi - / ( ) su dozvoljeni.
    /// </summary>
    public static class BalkanskiTelefon
    {
        /// <summary>Pozivni broj → (država u akuzativu, min i max cifara posle pozivnog).</summary>
        private static readonly Dictionary<string, (string Drzava, int Min, int Max)> Pozivni = new()
        {
            ["381"] = ("Srbiju", 8, 9),
            ["382"] = ("Crnu Goru", 8, 8),
            ["383"] = ("Kosovo", 8, 8),
            ["385"] = ("Hrvatsku", 8, 9),
            ["386"] = ("Sloveniju", 8, 8),
            ["387"] = ("BiH", 8, 9),
            ["389"] = ("Severnu Makedoniju", 8, 8),
            ["355"] = ("Albaniju", 8, 9),
            ["359"] = ("Bugarsku", 8, 9),
            ["40"] = ("Rumuniju", 9, 9),
        };

        private static readonly Regex NedozvoljeniZnakovi = new(@"[^\d\s\-\/()+]");
        private static readonly Regex Razdvajaci = new(@"[\s\-\/()]");

        /// <summary>Vraća poruku o grešci, ili null ako je broj ispravan (prazna vrednost je ispravna).</summary>
        public static string? Proveri(string? vrednost)
        {
            var v = (vrednost ?? string.Empty).Trim();
            if (v.Length == 0) return null;

            if (NedozvoljeniZnakovi.IsMatch(v))
                return "Dozvoljene su samo cifre, razmak i znakovi + - / ( ).";
            if (v.LastIndexOf('+') > 0)
                return "Znak + može biti samo na početku broja.";

            var cifre = Razdvajaci.Replace(v, string.Empty);
            string? bezPrefiksa = cifre.StartsWith('+') ? cifre[1..]
                : cifre.StartsWith("00") ? cifre[2..]
                : null;

            // Sa pozivnim brojem
            if (bezPrefiksa != null)
            {
                var kod = Pozivni.Keys.FirstOrDefault(k => bezPrefiksa.StartsWith(k));
                if (kod == null)
                {
                    return Pozivni.Keys.Any(k => k.StartsWith(bezPrefiksa))
                        ? "Unesite ceo pozivni broj (npr. +381)."
                        : $"Nepoznat pozivni broj. Podržani: {string.Join(", ", Pozivni.Keys.Select(k => "+" + k))}.";
                }

                var (drzava, min, max) = Pozivni[kod];
                var broj = bezPrefiksa[kod.Length..];
                if (broj.StartsWith('0'))
                    return $"Posle pozivnog broja izostavite 0 (npr. +{kod} 6…, a ne +{kod} 06…).";
                if (broj.Length < min || broj.Length > max)
                {
                    var opseg = min == max ? $"{min}" : $"{min}–{max}";
                    return $"Broj za {drzava} (+{kod}) mora imati {opseg} cifara posle pozivnog broja (uneto: {broj.Length}).";
                }
                return null;
            }

            // Bez pozivnog broja: 0 + 8–9 cifara
            if (cifre.StartsWith('0'))
            {
                return cifre.Length is >= 9 and <= 10
                    ? null
                    : $"Broj koji počinje sa 0 mora imati 9–10 cifara (uneto: {cifre.Length}).";
            }

            return "Broj mora početi pozivnim brojem (+381… ili 00381…) ili sa 0.";
        }
    }
}
