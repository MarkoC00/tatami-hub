export enum Pol {
  Muski = 'Muski',
  Zenski = 'Zenski'
}

export enum Pojas {
  Beli = 'Beli',
  Zuti = 'Zuti',
  Narandast = 'Narandast',
  Zeleni = 'Zeleni',
  Plavi = 'Plavi',
  Braon = 'Braon',
  Crni = 'Crni'
}

export interface ITakmicar {
  id: number;
  klubId: number;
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
  ime: string = '';
  prezime: string = '';
  datumRodjenja: string | Date = '';
  pol: Pol = Pol.Muski;
  tezina: number = 0;
  pojas: Pojas = Pojas.Beli;

  constructor(data?: Partial<Takmicar>) {
    Object.assign(this, data);
  }

  get fullName(): string {
    return `${this.ime} ${this.prezime}`;
  }
}
