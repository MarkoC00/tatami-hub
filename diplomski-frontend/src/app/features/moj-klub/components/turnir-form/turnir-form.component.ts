import { Component, input, output, OnInit, DestroyRef, inject, ChangeDetectionStrategy } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Turnir, ITurnir, Valuta, TipTakmicenja } from '../../../../core/models/turnir.model';
import { SrpskiValidatori } from '../../../../core/validators/validators';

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
  sacuvano = output<Partial<ITurnir>>();
  otkazano = output<void>();

  forma!: FormGroup;

  valute = [
    { vrednost: Valuta.EUR, oznaka: 'EUR (€)' },
    { vrednost: Valuta.RSD, oznaka: 'RSD (din)' },
    { vrednost: Valuta.USD, oznaka: 'USD ($)' },
  ];

  tipoviTakmicenja = [
    { vrednost: TipTakmicenja.Prvenstvo, oznaka: 'Prvenstvo' },
    { vrednost: TipTakmicenja.Kup, oznaka: 'Kup' },
    { vrednost: TipTakmicenja.Pozivni, oznaka: 'Pozivni turnir' },
  ];

  get rezimUredjivanja() {
    return !!this.turnir();
  }

  constructor(private fb: FormBuilder) {}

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
      kontaktTelefon: [t?.kontaktTelefon ?? '', [Validators.required, SrpskiValidatori.telefon()]],
      opis: [t?.opis ?? ''],
      valuta: [t?.valuta ?? Valuta.EUR, Validators.required],
      tipTakmicenja: [t?.tipTakmicenja ?? TipTakmicenja.Prvenstvo, Validators.required],
      kontenzacijaPojedinacne: [
        t?.kontenzacijaPojedinacne ?? 0,
        [Validators.required, Validators.min(0)],
      ],
      kontenzacijaEkipne: [t?.kontenzacijaEkipne ?? 0, [Validators.required, Validators.min(0)]],
    });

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
      valuta: v.valuta,
      tipTakmicenja: v.tipTakmicenja,
      kontenzacijaPojedinacne: +v.kontenzacijaPojedinacne,
      kontenzacijaEkipne: +v.kontenzacijaEkipne,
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
}
