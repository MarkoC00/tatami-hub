export interface IKlub {
  id: number;
  naziv: string;
  grad: string;
  drzava: string;
  adresa: string;
  postanskiBroj: number;
  email?: string;
  brojTelefona: string;
  trener?: string;
}

export class Klub implements IKlub {
  id: number = 0;
  naziv: string = '';
  grad: string = '';
  drzava: string = '';
  adresa: string = '';
  postanskiBroj: number = 0;
  email?: string = '';
  brojTelefona: string = '';
  trener?: string = '';

  constructor(data?: Partial<Klub>) {
    Object.assign(this, data);
  }
}
