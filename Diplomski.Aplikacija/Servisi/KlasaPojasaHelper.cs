using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Servisi
{
    // Preslikava pojas takmicara u kata klasu (A-E) i u tezinsku klasu (A/B za kadete).
    // SKS sema definise: zuti=E, narandzasti(oranz)=D, zeleni=C, plavi=B, braon=A.
    // Pojasevi koji nisu eksplicitno navedeni (beli, crni) svrstavaju se po nivou.
    public static class KlasaPojasaHelper
    {
        public static Klasa KataKlasa(Pojas pojas) => pojas switch
        {
            Pojas.beli => Klasa.E,
            Pojas.zuti => Klasa.E,
            Pojas.narandzasti => Klasa.D,
            Pojas.zeleni => Klasa.C,
            Pojas.plavi => Klasa.B,
            Pojas.braon => Klasa.A,
            Pojas.crni => Klasa.A,
            _ => Klasa.E
        };

        // Borbe (kumite) klasifikacija po pojasu prati isti SKS mapping kao kata.
        // Belt→Class (newFeatures.txt): zuti→E, narandzasti→D, zeleni→C, plavi→B, braon+crni→A.
        public static Klasa KumiteKlasa(Pojas pojas) => KataKlasa(pojas);

        // Provera APS pravila: da li je belt-derivisana klasa takmicara u dozvoljenim klasama uzrasta.
        public static bool PojasDozvoljenZaUzrast(Pojas pojas, DozvoljeneKlase dozvoljene)
        {
            var klasa = KataKlasa(pojas);
            var flag = klasa switch
            {
                Klasa.A => DozvoljeneKlase.A,
                Klasa.B => DozvoljeneKlase.B,
                Klasa.C => DozvoljeneKlase.C,
                Klasa.D => DozvoljeneKlase.D,
                Klasa.E => DozvoljeneKlase.E,
                _ => DozvoljeneKlase.Nista
            };
            return (dozvoljene & flag) == flag;
        }

        // Kadeti: A klasa = napredni (plavi, braon, crni), B klasa = pocetni (beli, zuti, narandzasti, zeleni).
        public static TezinskaKlasa TezinskaKlasaPojasa(Pojas pojas) => pojas switch
        {
            Pojas.plavi => TezinskaKlasa.A,
            Pojas.braon => TezinskaKlasa.A,
            Pojas.crni => TezinskaKlasa.A,
            _ => TezinskaKlasa.B
        };
    }
}
