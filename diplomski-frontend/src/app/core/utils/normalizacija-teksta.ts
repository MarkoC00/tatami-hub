/**
 * Zajednička normalizacija teksta za pretrage (klubovi, takmičari).
 * Velika/mala slova i kvačice se ne razlikuju; "đ" bez kvačica se piše
 * i kao "dj" i kao "d", pa se prihvataju oba oblika.
 */

/** Mala slova, bez kvačica (č/ć→c, š→s, ž→z, đ→dj). */
export function normalizujTekst(tekst: string): string {
  return tekst
    .toLowerCase()
    .replace(/đ/g, 'dj')
    .normalize('NFD')
    .replace(/[̀-ͯ]/g, '')
    .trim();
}

/** Uneti termin razložen na normalizovane reči (prazan niz za prazan unos). */
export function reciPretrage(termin: string): string[] {
  return normalizujTekst(termin).split(/\s+/).filter(Boolean);
}

/** Tekst polja u oba oblika: "Đorđe" → ["djordje", "dorde"]. */
export function varijanteTeksta(tekst: string): string[] {
  const sa = normalizujTekst(tekst);
  const bez = normalizujTekst(tekst.replace(/đ/gi, 'd'));
  return sa === bez ? [sa] : [sa, bez];
}

/** Da li se (normalizovana) reč nalazi u bilo kom od polja. */
export function recUPoljima(rec: string, polja: readonly (string | null | undefined)[]): boolean {
  return polja.some((p) => !!p && varijanteTeksta(p).some((v) => v.includes(rec)));
}
