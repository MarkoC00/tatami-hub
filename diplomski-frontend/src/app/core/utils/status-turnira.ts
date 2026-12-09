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
