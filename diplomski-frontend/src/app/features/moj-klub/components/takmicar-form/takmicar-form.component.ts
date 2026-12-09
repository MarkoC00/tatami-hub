import { Component, input, output, OnInit, ChangeDetectionStrategy } from '@angular/core';

import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Takmicar, ITakmicar, Pol, Pojas } from '../../../../core/models/takmicar.model';
import { SrpskiValidatori } from '../../../../core/validators/validators';
import { AutoFokusDirective } from '../../../../shared/directives/auto-fokus.directive';

@Component({
  selector: 'app-takmicar-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule, AutoFokusDirective],
  templateUrl: './takmicar-form.component.html',
  styleUrl: './takmicar-form.component.css',
})
export class TakmicarFormComponent implements OnInit {
  takmicar = input<Takmicar>();
  klubId = input.required<number>();
  sacuvano = output<ITakmicar>();
  otkazano = output<void>();

  forma!: FormGroup;
  vrednostiPola = [
    { value: Pol.muski, label: 'Muški' },
    { value: Pol.zenski, label: 'Ženski' },
  ];
  vrednostiPojasa = Object.values(Pojas).map((v) => ({ value: v, label: this.oznakaPojasa(v) }));

  /** Najmanji i najveći broj godina takmičara (isto kao TakmicarValidator na backendu). */
  readonly minGodina = 3;
  readonly maxGodina = 80;
  /** Granice za input type="date" (yyyy-mm-dd): bez budućih datuma; godina ostaje 4-cifrena. */
  readonly danas = TakmicarFormComponent.uFormat(new Date());
  readonly najranijiDatum = TakmicarFormComponent.uFormat(
    new Date(new Date().getFullYear() - this.maxGodina - 1, 0, 1),
  );

  get rezimUredjivanja() {
    return !!this.takmicar();
  }

  constructor(private fb: FormBuilder) {}

  ngOnInit(): void {
    const t = this.takmicar();
    this.forma = this.fb.group({
      ime: [
        t?.ime ?? '',
        [
          Validators.required,
          Validators.minLength(2),
          SrpskiValidatori.pocetnoVelikoSlovo(),
          SrpskiValidatori.samoSlova(),
        ],
      ],
      prezime: [
        t?.prezime ?? '',
        [
          Validators.required,
          Validators.minLength(2),
          SrpskiValidatori.pocetnoVelikoSlovo(),
          SrpskiValidatori.samoSlova(),
        ],
      ],
      datumRodjenja: [
        t ? this.formatDatum(t.datumRodjenja) : '',
        [Validators.required, SrpskiValidatori.opsegGodina(this.minGodina, this.maxGodina)],
      ],
      pol: [t?.pol ?? Pol.muski, Validators.required],
      tezina: [
        t?.tezina ?? '',
        [Validators.min(20), Validators.max(200), SrpskiValidatori.maxDveDecimale()],
      ],
      pojas: [t?.pojas ?? Pojas.beli, Validators.required],
    });
  }

  /**
   * Enter bilo gde u formi = klik na "Sačuvaj izmene" / "Dodaj takmičara".
   * Na dugmadima (Otkaži) Enter zadržava svoju ulogu. preventDefault sprečava
   * da browser pored ovoga pošalje formu još jednom.
   */
  naEnter(e: Event): void {
    const ke = e as KeyboardEvent;
    if (ke.isComposing || ke.target instanceof HTMLButtonElement) return;
    ke.preventDefault();
    this.potvrdi();
  }

  potvrdi(): void {
    if (this.forma.invalid) {
      this.forma.markAllAsTouched();
      return;
    }
    const v = this.forma.value;
    this.sacuvano.emit({
      id: this.takmicar()?.id ?? 0,
      klubId: this.klubId(),
      ime: v.ime,
      prezime: v.prezime,
      datumRodjenja: v.datumRodjenja,
      pol: v.pol,
      tezina: v.tezina === '' || v.tezina === null ? null : +v.tezina,
      pojas: v.pojas,
    });
  }

  /** Poruka o grešci za datum rođenja; prikazuje se čim se unos promeni. */
  porukaDatuma(): string | null {
    const c = this.forma.get('datumRodjenja');
    if (!c || c.valid || !(c.dirty || c.touched)) return null;
    if (c.hasError('required')) return 'Datum je obavezan.';
    if (c.hasError('datumNevalidan')) return 'Datum nije validan.';
    if (c.hasError('premlad')) {
      const min = c.getError('premlad').min as number;
      return `Takmičar mora imati najmanje ${min} ${TakmicarFormComponent.godinaTekst(min)}.`;
    }
    if (c.hasError('prestaro')) {
      return `Unesite ispravan datum rođenja (maks. ${c.getError('prestaro').max} godina).`;
    }
    return null;
  }

  /** 1 godinu → "godinu", 2–4 → "godine", ostalo → "godina". */
  private static godinaTekst(n: number): string {
    const d = n % 10;
    const dd = n % 100;
    if (d === 1 && dd !== 11) return 'godinu';
    if (d >= 2 && d <= 4 && (dd < 12 || dd > 14)) return 'godine';
    return 'godina';
  }

  /** Lokalni datum u formatu yyyy-mm-dd (za min/max atribute). */
  private static uFormat(d: Date): string {
    const mm = String(d.getMonth() + 1).padStart(2, '0');
    const dd = String(d.getDate()).padStart(2, '0');
    return `${d.getFullYear()}-${mm}-${dd}`;
  }

  private formatDatum(d: string | Date): string {
    if (!d) return '';
    const datum = new Date(d);
    return datum.toISOString().split('T')[0];
  }

  private oznakaPojasa(p: string): string {
    const mapa: Record<string, string> = {
      beli: 'Beli',
      zuti: 'Žuti',
      narandzasti: 'Narandžasti',
      zeleni: 'Zeleni',
      plavi: 'Plavi',
      braon: 'Braon',
      crni: 'Crni',
    };
    return mapa[p] ?? p;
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
