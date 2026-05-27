import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Takmicar, ITakmicar, Pol, Pojas } from '../../../../core/models/takmicar.model';

@Component({
  selector: 'app-takmicar-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './takmicar-form.component.html',
  styleUrl: './takmicar-form.component.css'
})
export class TakmicarFormComponent implements OnInit {
  @Input() takmicar?: Takmicar;
  @Input() klubId!: number;
  @Output() saved = new EventEmitter<ITakmicar>();
  @Output() cancelled = new EventEmitter<void>();

  form!: FormGroup;
  polOptions = Object.values(Pojas).map(v => ({ value: v, label: this.pojasLabel(v) }));
  polValues = [{ value: Pol.muski, label: 'Muški' }, { value: Pol.zenski, label: 'Ženski' }];
  pojasValues = Object.values(Pojas).map(v => ({ value: v, label: this.pojasLabel(v) }));

  get editMode() { return !!this.takmicar; }

  constructor(private fb: FormBuilder) {}

  ngOnInit(): void {
    const t = this.takmicar;
    this.form = this.fb.group({
      ime: [t?.ime ?? '', [Validators.required, Validators.minLength(2)]],
      prezime: [t?.prezime ?? '', [Validators.required, Validators.minLength(2)]],
      datumRodjenja: [t ? this.toDateString(t.datumRodjenja) : '', Validators.required],
      pol: [t?.pol ?? Pol.muski, Validators.required],
      tezina: [t?.tezina ?? '', [Validators.required, Validators.min(20), Validators.max(200)]],
      pojas: [t?.pojas ?? Pojas.beli, Validators.required]
    });
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.value;
    this.saved.emit({
      id: this.takmicar?.id ?? 0,
      klubId: this.klubId,
      ime: v.ime,
      prezime: v.prezime,
      datumRodjenja: v.datumRodjenja,
      pol: v.pol,
      tezina: +v.tezina,
      pojas: v.pojas
    });
  }

  private toDateString(d: string | Date): string {
    if (!d) return '';
    const date = new Date(d);
    return date.toISOString().split('T')[0];
  }

  private pojasLabel(p: string): string {
    const map: Record<string, string> = {
      beli: 'Beli', zuti: 'Žuti', narandast: 'Narandžasti',
      zeleni: 'Zeleni', plavi: 'Plavi', braon: 'Braon', crni: 'Crni'
    };
    return map[p] ?? p;
  }

  err(field: string): boolean {
    const c = this.form.get(field);
    return !!(c?.invalid && c?.touched);
  }
}
