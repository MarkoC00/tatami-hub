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
  tezina?: number | null;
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
  tezina?: number | null = null;
  pojas: Pojas = Pojas.beli;

  constructor(data?: Partial<Takmicar>) {
    Object.assign(this, data);
  }

  get punoIme(): string {
    return `${this.ime} ${this.prezime}`;
  }
}
