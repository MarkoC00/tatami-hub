import { Component, input, output, OnInit, ChangeDetectionStrategy } from '@angular/core';

import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Takmicar, ITakmicar, Pol, Pojas } from '../../../../core/models/takmicar.model';
import { SrpskiValidatori } from '../../../../core/validators/validators';

@Component({
  selector: 'app-takmicar-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule],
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
        [Validators.required, SrpskiValidatori.opsegGodina(5, 80)],
      ],
      pol: [t?.pol ?? Pol.muski, Validators.required],
      tezina: [
        t?.tezina ?? '',
        [Validators.min(20), Validators.max(200), SrpskiValidatori.maxDveDecimale()],
      ],
      pojas: [t?.pojas ?? Pojas.beli, Validators.required],
    });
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
