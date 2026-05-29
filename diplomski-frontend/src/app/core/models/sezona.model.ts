export enum Disciplina {
  Borbe = 'Borbe',
  Kate = 'Kate'
}

export enum TipTakmicenja {
  Prvenstvo = 'Prvenstvo',
  Kup = 'Kup',
  Pozivni = 'Pozivni'
}

export enum Klasa {
  A = 'A',
  B = 'B',
  C = 'C',
  D = 'D',
  E = 'E'
}

export enum TezinskaKlasa {
  A = 'A',
  B = 'B'
}

// Bitmaska — koristi pojedinacne flag-ove ili Sve.
export enum DozvoljeneKlase {
  Nista = 0,
  A = 1,
  B = 2,
  C = 4,
  D = 8,
  E = 16,
  Sve = 31
}

export interface IUzrasnaKategorijaTemplate {
  id: number;
  naziv: string;
  disciplina: Disciplina;
  redosled: number;
  dozvoljeneKlase: DozvoljeneKlase;
}

export enum Pol {
  muski = 'muski',
  zenski = 'zenski'
}

export interface ISezona {
  id: number;
  naziv: string;
  aktivna: boolean;
}

export interface IUzrasnaKategorija {
  id: number;
  sezonaId: number;
  naziv: string;
  disciplina: Disciplina;
  godisteMin?: number | null;
  godisteMax?: number | null;
  redosled: number;
  templateId?: number | null;
  dozvoljeneKlase?: DozvoljeneKlase;
}

export interface ITezinskaKategorija {
  id: number;
  sezonaId: number;
  uzrasnaKategorijaId: number;
  pol: Pol;
  tipTakmicenja: TipTakmicenja;
  klasa?: TezinskaKlasa | null;
  oznaka: string;
  granicaDo?: number | null;
  redosled: number;
}

export interface IKataKategorija {
  id: number;
  sezonaId: number;
  uzrasnaKategorijaId: number;
  tipTakmicenja: TipTakmicenja;
  apsolutno: boolean;
  ekipno: boolean;
  oznaka: string;
  redosled: number;
  klase: Klasa[];
}

export interface ISezonaKonfiguracija {
  sezona: ISezona;
  uzrasneKategorije: IUzrasnaKategorija[];
  tezinskeKategorije: ITezinskaKategorija[];
  kataKategorije: IKataKategorija[];
}
