import { ITakmicar } from '../models/takmicar.model';
import { reciPretrage, recUPoljima } from './normalizacija-teksta';

/**
 * Pretraga takmičara po imenu i prezimenu — jedino mesto sa ovom logikom.
 * Koriste je Moj klub (tab Takmičari) i forma za prijavu na turnir.
 *
 * Pravila:
 * - samo ime, samo prezime ili oba, bilo kojim redosledom;
 * - svaka uneta reč mora da se nađe u imenu ili prezimenu (dovoljan je deo reči);
 * - velika/mala slova i kvačice se ne razlikuju ("dorde" i "djordje" nalaze "Đorđe");
 * - prazan unos vraća sve takmičare.
 */
export function filtrirajTakmicare<T extends Pick<ITakmicar, 'ime' | 'prezime'>>(
  takmicari: readonly T[],
  termin: string,
): T[] {
  const reci = reciPretrage(termin);
  if (reci.length === 0) return [...takmicari];
  return takmicari.filter((t) => reci.every((rec) => recUPoljima(rec, [t.ime, t.prezime])));
}
