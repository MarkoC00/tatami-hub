export interface MecTakmicar {
  prijavaId: number;
  takmicarId: number;
  ime: string;
  prezime: string;
  klub?: string;
  grad?: string;
  pozicija: number;
}

export interface MecZrebanja {
  id: number;
  noga: number | null;
  runda: number;
  brojMecaURundi: number;
  takmicar1: MecTakmicar | null;
  takmicar1JeBye: boolean;
  takmicar2: MecTakmicar | null;
  takmicar2JeBye: boolean;
  pobednik: MecTakmicar | null;
  jeTreceMesto: boolean;
  jeFinale: boolean;
}

export interface ZrebKategorija {
  id: number;
  naziv: string;
  prijave: ZrebPrijava[];
  mecevi: MecZrebanja[] | null;
}

export interface ZrebPrijava {
  pozicija: number;
  takmicarId: number;
  ime: string | null;
  prezime: string | null;
  klub?: string | null;
  grad?: string | null;
}

export interface RezultatiZreba {
  turnirId: number;
  napravljeno: string;
  kategorije: ZrebKategorija[];
}
