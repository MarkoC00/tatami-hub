export interface IKlub {
  id: number;
  naziv: string;
  grad: string;
  drzava: string;
  email: string;
  kontaktTelefon: string;
  predsednik?: string;
}

export class Klub implements IKlub {
  id: number = 0;
  naziv: string = '';
  grad: string = '';
  drzava: string = '';
  email: string = '';
  kontaktTelefon: string = '';
  predsednik?: string = '';

  constructor(data?: Partial<Klub>) {
    Object.assign(this, data);
  }
}
