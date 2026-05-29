import { Pol } from './takmicar.model';
import { TipPrijave } from './turnir.model';

export interface IEkipaClan {
  takmicarId: number;
  ime: string;
  prezime: string;
  pol: Pol;
}

export interface IEkipa {
  id: number;
  naziv: string;
  klubId: number;
  klubNaziv?: string;
  turnirId: number;
  tipPrijave: TipPrijave;
  pol: Pol;
  uzrasnaKategorijaId: number;
  uzrasnaKategorijaNaziv?: string;
  clanovi: IEkipaClan[];
}

export interface IEkipaKreiranje {
  naziv: string;
  uzrasnaKategorijaId: number;
  pol?: Pol | null;
  takmicarIds: number[];
}
