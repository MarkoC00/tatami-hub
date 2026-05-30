import { MecZrebanja } from '../../../core/models/mec-zrebanja.model';

export function imaDveNoge(mecevi: MecZrebanja[]): boolean {
  return mecevi.some(m => m.noga === 2);
}

export function meceviNoge(mecevi: MecZrebanja[], n: number): MecZrebanja[] {
  return mecevi
    .filter(m => m.noga === n && !m.jeFinale && !m.jeTreceMesto)
    .sort((a, b) => a.runda - b.runda || a.brojMecaURundi - b.brojMecaURundi);
}

export function rundeZaNoge(mecevi: MecZrebanja[], noga: number): number[] {
  const maks = Math.max(...meceviNoge(mecevi, noga).map(m => m.runda), 0);
  return Array.from({ length: maks }, (_, i) => i + 1);
}

export function meceviRunde(mecevi: MecZrebanja[], noga: number, runda: number): MecZrebanja[] {
  return mecevi
    .filter(m => m.noga === noga && m.runda === runda && !m.jeFinale && !m.jeTreceMesto)
    .sort((a, b) => a.brojMecaURundi - b.brojMecaURundi);
}

export function paroviMeceva(mecevi: MecZrebanja[], noga: number, runda: number): [MecZrebanja, MecZrebanja | null][] {
  const lista = meceviRunde(mecevi, noga, runda);
  const parovi: [MecZrebanja, MecZrebanja | null][] = [];
  for (let i = 0; i < lista.length; i += 2) {
    parovi.push([lista[i], lista[i + 1] ?? null]);
  }
  return parovi;
}

export function nadjiFinale(mecevi: MecZrebanja[]): MecZrebanja | null {
  return mecevi.find(m => m.jeFinale) ?? null;
}

export function nadjiTreceMestoGrand(mecevi: MecZrebanja[]): MecZrebanja | null {
  return mecevi.find(m => m.jeTreceMesto && m.noga === null) ?? null;
}

export function nadjiTreceMestoJednaNoga(mecevi: MecZrebanja[]): MecZrebanja | null {
  return mecevi.find(m => m.jeTreceMesto && m.noga !== null) ?? null;
}
