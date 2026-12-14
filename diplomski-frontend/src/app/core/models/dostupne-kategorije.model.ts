/** Kata kategorija u koju takmičar sme (GET /turniri/{id}/dostupne-kategorije). */
export interface KataOpcija {
  id: number;
  oznaka: string;
  naziv: string;
  apsolutno: boolean;
}

/** Težinska kategorija u koju takmičar sme; `podrazumevana` = ona koju bi izabrao automatski žreb. */
export interface BorbeOpcija {
  id: number;
  oznaka: string;
  naziv: string;
  podrazumevana: boolean;
}

/** Ekipne borbe nemaju posebne kategorije — grupa je uzrast + pol (samo prikaz). */
export interface EkipneBorbeOpcija {
  oznaka: string;
  naziv: string;
}

/** Kate: više izbora (npr. C klasa i APS). Borbe i ekipne kate: tačno jedan izbor. */
export interface DostupneKategorije {
  kate: KataOpcija[];
  borbe: BorbeOpcija[];
  ekipnoKate: KataOpcija[];
  ekipnoBorbe: EkipneBorbeOpcija[];
}

/** Izbor konkretnih kategorija koji se šalje uz prijavu. */
export interface IzborKategorija {
  kataKategorijeIds?: number[];
  tezinskaKategorijaId?: number;
  ekipnaKataKategorijaId?: number;
}
