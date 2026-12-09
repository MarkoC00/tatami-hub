import { IKlub } from '../models/klub.model';
import { reciPretrage, recUPoljima } from './normalizacija-teksta';

/**
 * Pretraga klubova — jedino mesto sa ovom logikom.
 * Koriste je admin konzola (tab Klubovi) i javna stranica /klubovi.
 *
 * Pravila:
 * - pretražuju se naziv, grad, država, email, broj telefona i trener;
 * - velika/mala slova i kvačice se ne razlikuju (normalizacija-teksta.ts) ("cacak" nalazi "Čačak",
 *   a "Đorđe" se nalazi i kao "djordje" i kao "dorde");
 * - više reči: svaka reč mora da se nađe u nekom od polja ("beograd marko");
 * - telefon se poredi samo po ciframa, a +381 / 00381 se tretiraju kao 0
 *   ("064 123", "+381 64 123" i "064/123" nalaze isti broj);
 * - prazan unos vraća sve klubove.
 */
export function filtrirajKlubove<T extends IKlub>(klubovi: readonly T[], termin: string): T[] {
  const reci = reciPretrage(termin);
  if (reci.length === 0) return [...klubovi];
  return klubovi.filter((k) => reci.every((rec) => recOdgovaraKlubu(rec, k)));
}

function recOdgovaraKlubu(rec: string, k: IKlub): boolean {
  const tekstualnaPolja = [k.naziv, k.grad, k.drzava, k.email, k.brojTelefona, k.trener];
  if (recUPoljima(rec, tekstualnaPolja)) return true;

  // Telefon po ciframa (reč mora imati bar jednu cifru)
  const cifreReci = normalizujTelefon(rec);
  return cifreReci.length > 0 && normalizujTelefon(k.brojTelefona ?? '').includes(cifreReci);
}

/** Samo cifre; međunarodni pozivni za Srbiju (+381 / 00381) postaje 0. */
export function normalizujTelefon(tekst: string): string {
  const cifre = tekst.replace(/\D/g, '');
  if (cifre.startsWith('00381')) return '0' + cifre.slice(5);
  if (cifre.startsWith('381')) return '0' + cifre.slice(3);
  return cifre;
}
