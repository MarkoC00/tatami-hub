export interface PaginiraniOdgovor<T> {
  stavke: T[];
  ukupno: number;
  stranica: number;
  velicinaStranice: number;
  ukupnoStranica?: number;
}
