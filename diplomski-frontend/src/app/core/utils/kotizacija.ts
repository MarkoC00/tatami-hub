/**
 * Prikaz kotizacije, npr. "1500 RSD / 13 EUR"; iznos 0 se ne prikazuje.
 * Koriste ga detalji turnira i admin (Informacije o zahtevu).
 */
export function prikazKotizacije(rsd: number | null | undefined, eur: number | null | undefined): string {
  const delovi: string[] = [];
  if (rsd && rsd > 0) delovi.push(`${rsd} RSD`);
  if (eur && eur > 0) delovi.push(`${eur} EUR`);
  return delovi.join(' / ');
}
