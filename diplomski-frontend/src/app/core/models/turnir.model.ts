export enum TipPrijave {
  PojedinacneKate = 'PojedinacneKate',
  PojedinacneBorbe = 'PojedinacneBorbe',
  EkipnoKate = 'EkipnoKate',
  EkipnoBorbe = 'EkipnoBorbe'
}

export enum StatusTurnira {
  NaCekanju = 'NaCekanju',
  Aktivan = 'Aktivan',
  Odbijen = 'Odbijen',
  UToku = 'UToku',
  Zavrsen = 'Zavrsen'
}

export enum TipTakmicenja {
  Prvenstvo = 'Prvenstvo',
  Kup = 'Kup',
  Pozivni = 'Pozivni'
}

export interface ITurnir {
  id: number;
  naziv: string;
  opis?: string;
  grad: string;
  drzava: string;
  adresa?: string;
  mestoOdrzavanja: string;
  datumPocetkaPrijave: string | Date;
  datumZavrsetkaPrijave: string | Date;
  datumOdrzavanja: string | Date;
  duzinaTrajanja: number;
  organizator: string;
  organizatorKlub?: string;
  email: string;
  kontaktTelefon: string;
  kotizacijaPojedinacneRsd: number;
  kotizacijaEkipneRsd: number;
  kotizacijaPojedinacneEur: number;
  kotizacijaEkipneEur: number;
  brojPrijavljenih: number;
  status: StatusTurnira;
  podnosilacKlubId?: number;
  sezonaId?: number | null;
  tipTakmicenja: TipTakmicenja;
  /** Postoji li izvlačenje — popunjava samo GET /turniri/{id} (ostali odgovori: false). */
  imaZreb?: boolean;
}

export class Turnir implements ITurnir {
  id: number = 0;
  naziv: string = '';
  opis?: string = '';
  grad: string = '';
  drzava: string = '';
  adresa?: string = '';
  mestoOdrzavanja: string = '';
  datumPocetkaPrijave: string | Date = '';
  datumZavrsetkaPrijave: string | Date = '';
  datumOdrzavanja: string | Date = '';
  duzinaTrajanja: number = 1;
  organizator: string = '';
  organizatorKlub?: string = '';
  email: string = '';
  kontaktTelefon: string = '';
  kotizacijaPojedinacneRsd: number = 0;
  kotizacijaEkipneRsd: number = 0;
  kotizacijaPojedinacneEur: number = 0;
  kotizacijaEkipneEur: number = 0;
  brojPrijavljenih: number = 0;
  status: StatusTurnira = StatusTurnira.Aktivan;
  podnosilacKlubId?: number;
  sezonaId?: number | null;
  tipTakmicenja: TipTakmicenja = TipTakmicenja.Prvenstvo;
  imaZreb?: boolean = false;

  constructor(data?: Partial<Turnir>) {
    Object.assign(this, data);
  }

  get jePrijavaOtvorena(): boolean {
    const now = new Date();
    const start = new Date(this.datumPocetkaPrijave);
    const end = new Date(this.datumZavrsetkaPrijave);
    return now >= start && now <= end;
  }

  get daniDoTurnira(): number {
    const now = new Date();
    const turnir = new Date(this.datumOdrzavanja);
    const diff = turnir.getTime() - now.getTime();
    return Math.ceil(diff / (1000 * 3600 * 24));
  }
}
