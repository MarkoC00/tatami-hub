export enum Pol {
  muski = 'muski',
  zenski = 'zenski'
}

export enum Pojas {
  beli = 'beli',
  zuti = 'zuti',
  narandzasti = 'narandzasti',
  zeleni = 'zeleni',
  plavi = 'plavi',
  crveni = 'crveni',
  braon = 'braon',
  crni = 'crni'
}

export interface ITakmicar {
  id: number;
  klubId: number;
  klubNaziv?: string;
  ime: string;
  prezime: string;
  datumRodjenja: string | Date;
  pol: Pol;
  tezina: number;
  pojas: Pojas;
}

export class Takmicar implements ITakmicar {
  id: number = 0;
  klubId: number = 0;
  klubNaziv?: string;
  ime: string = '';
  prezime: string = '';
  datumRodjenja: string | Date = '';
  pol: Pol = Pol.muski;
  tezina: number = 0;
  pojas: Pojas = Pojas.beli;

  constructor(data?: Partial<Takmicar>) {
    Object.assign(this, data);
  }

  get punoIme(): string {
    return `${this.ime} ${this.prezime}`;
  }
}
