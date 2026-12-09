import {
  Component,
  input,
  output,
  OnInit,
  DestroyRef,
  inject,
  effect,
  ChangeDetectionStrategy,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Turnir, ITurnir, TipTakmicenja } from '../../../../core/models/turnir.model';
import { IKlub } from '../../../../core/models/klub.model';
import { SrpskiValidatori } from '../../../../core/validators/validators';
import { balkanskiTelefon, porukaTelefona } from '../../../../core/validators/telefon.validator';

@Component({
  selector: 'app-turnir-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule],
  templateUrl: './turnir-form.component.html',
  styleUrl: './turnir-form.component.css',
})
export class TurnirFormComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  turnir = input<Turnir>();
  /** Ulogovani klub — za novi zahtev popunjava podatke o organizatoru. */
  klub = input<IKlub | null>(null);
  sacuvano = output<Partial<ITurnir>>();
  otkazano = output<void>();

  forma!: FormGroup;

  /** Kotizacija: jedan red po valuti, u svakom pojedinačne i ekipne. */
  redoviKotizacije = [
    {
      valuta: 'RSD',
      polja: [
        { kontrola: 'kotizacijaPojedinacneRsd', oznaka: 'Pojedinačne Kate / Borbe (RSD) *' },
        { kontrola: 'kotizacijaEkipneRsd', oznaka: 'Ekipne Kate / Borbe (RSD) *' },
      ],
    },
    {
      valuta: 'EUR',
      polja: [
        { kontrola: 'kotizacijaPojedinacneEur', oznaka: 'Pojedinačne Kate / Borbe (EUR) *' },
        { kontrola: 'kotizacijaEkipneEur', oznaka: 'Ekipne Kate / Borbe (EUR) *' },
      ],
    },
  ];

  tipoviTakmicenja = [
    { vrednost: TipTakmicenja.Prvenstvo, oznaka: 'Prvenstvo' },
    { vrednost: TipTakmicenja.Kup, oznaka: 'Kup' },
    { vrednost: TipTakmicenja.Pozivni, oznaka: 'Pozivni turnir' },
  ];

  get rezimUredjivanja() {
    return !!this.turnir();
  }

  constructor(private fb: FormBuilder) {
    // Klub može stići i posle otvaranja forme — tada popuni ono što je još prazno.
    effect(() => this.popuniIzKluba(this.klub()));
  }

  /**
   * Novi zahtev: organizator = trener kluba (ako postoji), email i telefon kluba,
   * klub organizatora = naziv kluba. Menja samo prazna polja koja korisnik nije dirao;
   * pri izmeni postojećeg turnira se ne primenjuje.
   */
  private popuniIzKluba(k: IKlub | null): void {
    if (!this.forma || !k || this.rezimUredjivanja) return;
    const vrednosti: Record<string, string | undefined> = {
      organizator: k.trener,
      email: k.email,
      kontaktTelefon: k.brojTelefona,
      organizatorKlub: k.naziv,
    };
    for (const [polje, vrednost] of Object.entries(vrednosti)) {
      const c = this.forma.get(polje);
      if (c && vrednost?.trim() && !c.value && !c.dirty) c.setValue(vrednost.trim());
    }
  }

  ngOnInit(): void {
    const t = this.turnir();
    this.forma = this.fb.group({
      naziv: [
        t?.naziv ?? '',
        [Validators.required, Validators.minLength(3), SrpskiValidatori.pocetnoVelikoSlovo()],
      ],
      grad: [
        t?.grad ?? '',
        [Validators.required, SrpskiValidatori.pocetnoVelikoSlovo(), SrpskiValidatori.samoSlova()],
      ],
      drzava: [
        t?.drzava ?? '',
        [Validators.required, SrpskiValidatori.pocetnoVelikoSlovo(), SrpskiValidatori.samoSlova()],
      ],
      adresa: [t?.adresa ?? ''],
      mestoOdrzavanja: [t?.mestoOdrzavanja ?? '', Validators.required],
      datumOdrzavanja: [
        t ? this.formatDatum(t.datumOdrzavanja) : '',
        [Validators.required, SrpskiValidatori.datumUBuducnosti()],
      ],
      duzinaTrajanja: [t?.duzinaTrajanja ?? 1, [Validators.required, Validators.min(1)]],
      datumPocetkaPrijave: [
        t ? this.formatDatumVreme(t.datumPocetkaPrijave) : '',
        [
          Validators.required,
          SrpskiValidatori.pocetakPreKraja('datumZavrsetkaPrijave'),
          SrpskiValidatori.pocetakPreTurnira('datumOdrzavanja'),
        ],
      ],
      datumZavrsetkaPrijave: [
        t ? this.formatDatumVreme(t.datumZavrsetkaPrijave) : '',
        [Validators.required, SrpskiValidatori.krajPrijavePreTurnira('datumOdrzavanja')],
      ],
      organizator: [t?.organizator ?? '', Validators.required],
      organizatorKlub: [t?.organizatorKlub ?? ''],
      email: [t?.email ?? '', [Validators.required, Validators.email]],
      kontaktTelefon: [t?.kontaktTelefon ?? '', [Validators.required, balkanskiTelefon()]],
      opis: [t?.opis ?? ''],
      tipTakmicenja: [t?.tipTakmicenja ?? TipTakmicenja.Prvenstvo, Validators.required],
      kotizacijaPojedinacneRsd: [
        t?.kotizacijaPojedinacneRsd ?? 0,
        [Validators.required, Validators.min(0)],
      ],
      kotizacijaEkipneRsd: [t?.kotizacijaEkipneRsd ?? 0, [Validators.required, Validators.min(0)]],
      kotizacijaPojedinacneEur: [
        t?.kotizacijaPojedinacneEur ?? 0,
        [Validators.required, Validators.min(0)],
      ],
      kotizacijaEkipneEur: [t?.kotizacijaEkipneEur ?? 0, [Validators.required, Validators.min(0)]],
    });
    this.popuniIzKluba(this.klub());

    const pocetak = this.forma.get('datumPocetkaPrijave')!;
    const kraj = this.forma.get('datumZavrsetkaPrijave')!;
    const odrzavanje = this.forma.get('datumOdrzavanja')!;

    kraj.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => pocetak.updateValueAndValidity({ emitEvent: false }));
    odrzavanje.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      pocetak.updateValueAndValidity({ emitEvent: false });
      kraj.updateValueAndValidity({ emitEvent: false });
    });
  }

  potvrdi(): void {
    if (this.forma.invalid) {
      this.forma.markAllAsTouched();
      return;
    }
    const v = this.forma.value;
    this.sacuvano.emit({
      id: this.turnir()?.id ?? 0,
      naziv: v.naziv,
      grad: v.grad,
      drzava: v.drzava,
      adresa: v.adresa || undefined,
      mestoOdrzavanja: v.mestoOdrzavanja,
      datumOdrzavanja: v.datumOdrzavanja,
      duzinaTrajanja: +v.duzinaTrajanja,
      datumPocetkaPrijave: v.datumPocetkaPrijave,
      datumZavrsetkaPrijave: v.datumZavrsetkaPrijave,
      organizator: v.organizator,
      organizatorKlub: v.organizatorKlub || undefined,
      email: v.email,
      kontaktTelefon: v.kontaktTelefon,
      opis: v.opis || undefined,
      tipTakmicenja: v.tipTakmicenja,
      kotizacijaPojedinacneRsd: +v.kotizacijaPojedinacneRsd,
      kotizacijaEkipneRsd: +v.kotizacijaEkipneRsd,
      kotizacijaPojedinacneEur: +v.kotizacijaPojedinacneEur,
      kotizacijaEkipneEur: +v.kotizacijaEkipneEur,
    });
  }

  private formatDatum(d: string | Date): string {
    if (!d) return '';
    return new Date(d).toISOString().split('T')[0];
  }

  private formatDatumVreme(d: string | Date): string {
    if (!d) return '';
    const dt = new Date(d);
    const pad = (n: number) => n.toString().padStart(2, '0');
    return `${dt.getFullYear()}-${pad(dt.getMonth() + 1)}-${pad(dt.getDate())}T${pad(dt.getHours())}:${pad(dt.getMinutes())}`;
  }

  jeNeispravno(polje: string): boolean {
    const c = this.forma.get(polje);
    return !!(c?.invalid && c?.touched);
  }

  imaGresku(polje: string, tip: string): boolean {
    const c = this.forma.get(polje);
    return !!(c?.touched && c?.hasError(tip));
  }

  /** Poruka o grešci za telefon; prikazuje se već dok korisnik kuca. */
  porukaTelefona(): string | null {
    return porukaTelefona(this.forma.get('kontaktTelefon'));
  }
}
