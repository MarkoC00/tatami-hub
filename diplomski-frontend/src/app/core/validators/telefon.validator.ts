import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/**
 * Validacija brojeva telefona za balkanske države.
 *
 * Upotreba u formi:
 *   brojTelefona: ['', [Validators.required, balkanskiTelefon()]]
 * i u komponenti/šablonu:
 *   porukaTelefona(this.forma.get('brojTelefona'))  // string | null
 */

/** Pozivni brojevi balkanskih država i broj cifara posle pozivnog (bez početne 0). */
const BALKAN_POZIVNI: Record<string, { drzava: string; min: number; max: number }> = {
  '381': { drzava: 'Srbiju', min: 8, max: 9 },
  '382': { drzava: 'Crnu Goru', min: 8, max: 8 },
  '383': { drzava: 'Kosovo', min: 8, max: 8 },
  '385': { drzava: 'Hrvatsku', min: 8, max: 9 },
  '386': { drzava: 'Sloveniju', min: 8, max: 8 },
  '387': { drzava: 'BiH', min: 8, max: 9 },
  '389': { drzava: 'Severnu Makedoniju', min: 8, max: 8 },
  '355': { drzava: 'Albaniju', min: 8, max: 9 },
  '359': { drzava: 'Bugarsku', min: 8, max: 9 },
  '40': { drzava: 'Rumuniju', min: 9, max: 9 },
};

/**
 * Broj telefona sa pozivnim (+381… / 00381…) ili bez njega (064…).
 * Razmaci i znakovi - / ( ) su dozvoljeni.
 * Greška nosi tekst za korisnika: `{ telefon: { poruka: string } }`.
 */
export function balkanskiTelefon(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const v = String(control.value ?? '').trim();
    if (!v) return null; // obaveznost proverava Validators.required
    const greska = (poruka: string): ValidationErrors => ({ telefon: { poruka } });

    if (/[^\d\s\-\/()+]/.test(v)) {
      return greska('Dozvoljene su samo cifre, razmak i znakovi + - / ( ).');
    }
    if (v.lastIndexOf('+') > 0) {
      return greska('Znak + može biti samo na početku broja.');
    }

    const cifre = v.replace(/[\s\-\/()]/g, '');
    const bezPrefiksa = cifre.startsWith('+')
      ? cifre.slice(1)
      : cifre.startsWith('00')
        ? cifre.slice(2)
        : null;

    // Sa pozivnim brojem
    if (bezPrefiksa !== null) {
      const kodovi = Object.keys(BALKAN_POZIVNI);
      const kod = kodovi.find((k) => bezPrefiksa.startsWith(k));
      if (!kod) {
        return kodovi.some((k) => k.startsWith(bezPrefiksa))
          ? greska('Unesite ceo pozivni broj (npr. +381).')
          : greska(`Nepoznat pozivni broj. Podržani: ${kodovi.map((k) => '+' + k).join(', ')}.`);
      }
      const { drzava, min, max } = BALKAN_POZIVNI[kod];
      const broj = bezPrefiksa.slice(kod.length);
      if (broj.startsWith('0')) {
        return greska(`Posle pozivnog broja izostavite 0 (npr. +${kod} 6…, a ne +${kod} 06…).`);
      }
      if (broj.length < min || broj.length > max) {
        const opseg = min === max ? `${min}` : `${min}–${max}`;
        return greska(
          `Broj za ${drzava} (+${kod}) mora imati ${opseg} cifara posle pozivnog broja (uneto: ${broj.length}).`,
        );
      }
      return null;
    }

    // Bez pozivnog broja: 0 + 8–9 cifara
    if (cifre.startsWith('0')) {
      return cifre.length >= 9 && cifre.length <= 10
        ? null
        : greska(`Broj koji počinje sa 0 mora imati 9–10 cifara (uneto: ${cifre.length}).`);
    }

    return greska('Broj mora početi pozivnim brojem (+381… ili 00381…) ili sa 0.');
  };
}

/**
 * Poruka o grešci za polje telefona, ili null ako je sve u redu.
 * Prikazuje se već dok korisnik kuca (dirty), ne tek kad napusti polje.
 */
export function porukaTelefona(
  control: AbstractControl | null,
  porukaObavezno = 'Telefon je obavezan.',
): string | null {
  if (!control || control.valid || !(control.dirty || control.touched)) return null;
  if (control.hasError('required')) return porukaObavezno;
  return control.getError('telefon')?.poruka ?? null;
}
