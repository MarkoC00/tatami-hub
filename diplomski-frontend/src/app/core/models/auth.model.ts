export enum Uloga {
  Admin = 'Admin',
  Klub = 'Klub'
}

export interface ILoginRequest {
  korisnikIme: string;
  lozinka: string;
}

export interface IRegisterRequest {
  korisnikIme: string;
  lozinka: string;
  klubNaziv: string;
  grad: string;
  drzava: string;
  adresa: string;
  postanskiBroj: number;
  brojTelefona: string;
  email?: string;
  trener?: string;
}

export interface ITokenOdgovor {
  token: string;
  korisnikIme: string;
  uloga: Uloga;
  klubId?: number;
}

