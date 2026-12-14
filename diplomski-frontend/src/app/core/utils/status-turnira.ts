import { StatusTurnira } from '../models/turnir.model';

/**
 * Status turnira koji se prikazuje korisniku (badge), izračunat iz statusa u bazi i datuma.
 * Jedino mesto gde se ovo računa — koriste ga Home, Turniri, Admin, Moj klub i detalji turnira.
 */
export type VrstaStatusaTurnira = 'zavrsen' | 'uToku' | 'uskoro' | 'aktivne' | 'zatvorene';

export interface PrikazStatusaTurnira {
  vrsta: VrstaStatusaTurnira;
  /** Tekst za badge, npr. "Prijave aktivne" ili "Prijave od 15.12.2026." */
  oznaka: string;
  /** CSS klase za badge (globalne, iz theme.css). */
  klasa: string;
}

/** Polja turnira koja su potrebna za računanje (neka API odgovori nemaju sva polja). */
export interface PodaciZaStatusTurnira {
  status?: StatusTurnira;
  datumPocetkaPrijave?: string | Date | null;
  datumZavrsetkaPrijave: string | Date;
  datumOdrzavanja?: string | Date | null;
  duzinaTrajanja?: number | null;
}

/**
 * Redosled provere:
 * 1. Završen — status u bazi je Završen, ili su prošli svi dani održavanja turnira.
 * 2. U toku — status u bazi je U toku (izvlačenje pokrenuto).
 * 3. Prijave od [datum] — prijave još nisu počele.
 * 4. Prijave aktivne — kraj prijava je u budućnosti.
 * 5. Prijave zatvorene — kraj prijava je prošao.
 */
export function vrstaStatusaTurnira(
  t: PodaciZaStatusTurnira,
  sada: Date = new Date(),
): VrstaStatusaTurnira {
  if (t.status === StatusTurnira.Zavrsen || krajTurnira(t) <= sada) return 'zavrsen';
  if (t.status === StatusTurnira.UToku) return 'uToku';
  if (t.datumPocetkaPrijave && new Date(t.datumPocetkaPrijave) > sada) return 'uskoro';
  return new Date(t.datumZavrsetkaPrijave) > sada ? 'aktivne' : 'zatvorene';
}

export function prikazStatusaTurnira(
  t: PodaciZaStatusTurnira,
  sada: Date = new Date(),
): PrikazStatusaTurnira {
  const vrsta = vrstaStatusaTurnira(t, sada);
  const oznake: Record<VrstaStatusaTurnira, string> = {
    zavrsen: 'Turnir završen',
    uToku: 'U toku',
    uskoro: `Prijave od ${formatirajDatum(t.datumPocetkaPrijave)}`,
    aktivne: 'Prijave aktivne',
    zatvorene: 'Prijave zatvorene',
  };
  return { vrsta, oznaka: oznake[vrsta], klasa: `status-turnira status-turnira-${vrsta}` };
}

/** Grupa za redosled na listi turnira: manji broj = više na listi. */
const GRUPA_ZA_LISTU: Record<VrstaStatusaTurnira, number> = {
  zatvorene: 0, // rok za prijave istekao, turnir još nije završen — može da se pokrene
  uToku: 0,
  aktivne: 1,
  uskoro: 2,
  zavrsen: 3,
};

/**
 * Redosled za listu turnira (/turniri):
 * 1. prijave zatvorene ili u toku (turnir još nije završen), 2. prijave aktivne,
 * 3. prijave od [datum], 4. završeni.
 * U grupama 1–3 najbliži datum održavanja ide prvi, a završeni idu od najskorijeg.
 * Vraća novi niz; ulazni niz se ne menja.
 */
export function sortirajTurnireZaListu<T extends PodaciZaStatusTurnira>(
  turniri: readonly T[],
  sada: Date = new Date(),
): T[] {
  const vreme = (t: T) => (t.datumOdrzavanja ? new Date(t.datumOdrzavanja).getTime() : Number.MAX_SAFE_INTEGER);
  return turniri
    .map((t) => ({ t, grupa: GRUPA_ZA_LISTU[vrstaStatusaTurnira(t, sada)], vreme: vreme(t) }))
    .sort((a, b) => {
      if (a.grupa !== b.grupa) return a.grupa - b.grupa;
      return a.grupa === GRUPA_ZA_LISTU.zavrsen ? b.vreme - a.vreme : a.vreme - b.vreme;
    })
    .map((x) => x.t);
}

/**
 * Trenutak posle poslednjeg dana turnira (ponoć posle datuma održavanja + dužine trajanja).
 * Ako datum održavanja nije poznat, turnir se ne smatra završenim po datumu.
 */
function krajTurnira(t: PodaciZaStatusTurnira): Date {
  if (!t.datumOdrzavanja) return new Date(8640000000000000); // najkasniji mogući datum
  const kraj = new Date(t.datumOdrzavanja);
  kraj.setHours(0, 0, 0, 0);
  kraj.setDate(kraj.getDate() + Math.max(t.duzinaTrajanja ?? 1, 1));
  return kraj;
}

/** dd.MM.yyyy. */
function formatirajDatum(d: string | Date | null | undefined): string {
  if (!d) return '';
  const datum = new Date(d);
  const dd = String(datum.getDate()).padStart(2, '0');
  const mm = String(datum.getMonth() + 1).padStart(2, '0');
  return `${dd}.${mm}.${datum.getFullYear()}.`;
}
