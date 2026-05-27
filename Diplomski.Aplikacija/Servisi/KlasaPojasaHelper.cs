using Diplomski.Domen.Entiteti;

namespace Diplomski.Aplikacija.Servisi
{
    // Preslikava pojas takmicara u kata klasu (A-E) i u tezinsku klasu (A/B za kadete).
    // SKS sema definise: zuti=E, narandzasti(oranz)=D, zeleni=C, plavi=B, braon=A.
    // Pojasevi koji nisu eksplicitno navedeni (beli, crveni, crni) svrstavaju se po nivou.
    public static class KlasaPojasaHelper
    {
        public static Klasa KataKlasa(Pojas pojas) => pojas switch
        {
            Pojas.beli => Klasa.E,
            Pojas.zuti => Klasa.E,
            Pojas.narandzasti => Klasa.D,
            Pojas.zeleni => Klasa.C,
            Pojas.plavi => Klasa.B,
            Pojas.crveni => Klasa.A,
            Pojas.braon => Klasa.A,
            Pojas.crni => Klasa.A,
            _ => Klasa.E
        };

        // Kadeti: A klasa = napredni (plavi, crveni, braon, crni), B klasa = pocetni (beli, zuti, narandzasti, zeleni).
        public static TezinskaKlasa TezinskaKlasaPojasa(Pojas pojas) => pojas switch
        {
            Pojas.plavi => TezinskaKlasa.A,
            Pojas.crveni => TezinskaKlasa.A,
            Pojas.braon => TezinskaKlasa.A,
            Pojas.crni => TezinskaKlasa.A,
            _ => TezinskaKlasa.B
        };
    }
}
