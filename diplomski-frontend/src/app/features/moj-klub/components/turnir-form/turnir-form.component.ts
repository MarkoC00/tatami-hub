import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Turnir, ITurnir, TipPrijave } from '../../../../core/models/turnir.model';

@Component({
  selector: 'app-turnir-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './turnir-form.component.html',
  styleUrl: './turnir-form.component.css'
})
export class TurnirFormComponent implements OnInit {
  @Input() turnir?: Turnir;
  @Output() saved = new EventEmitter<Partial<ITurnir>>();
  @Output() cancelled = new EventEmitter<void>();

  form!: FormGroup;
  tipPrijaveOptions = [
    { value: TipPrijave.PojedinacneKate, label: 'Pojedinačne Kate' },
    { value: TipPrijave.PojedinacneBorbe, label: 'Pojedinačne Borbe' },
    { value: TipPrijave.EkipnoKate, label: 'Ekipno Kate' },
    { value: TipPrijave.EkipnoBorbe, label: 'Ekipno Borbe' }
  ];

  get editMode() { return !!this.turnir; }

  constructor(private fb: FormBuilder) {}

  ngOnInit(): void {
    const t = this.turnir;
    this.form = this.fb.group({
      naziv: [t?.naziv ?? '', Validators.required],
      grad: [t?.grad ?? '', Validators.required],
      drzava: [t?.drzava ?? '', Validators.required],
      adresa: [t?.adresa ?? ''],
      mestoOdrzavanja: [t?.mestoOdrzavanja ?? '', Validators.required],
      datumOdrzavanja: [t ? this.toDateString(t.datumOdrzavanja) : '', Validators.required],
      duzinaTrajanja: [t?.duzinaTrajanja ?? 1, [Validators.required, Validators.min(1)]],
      datumPocetkaPrijave: [t ? this.toDateTimeString(t.datumPocetkaPrijave) : '', Validators.required],
      datumZavrsetkaPrijave: [t ? this.toDateTimeString(t.datumZavrsetkaPrijave) : '', Validators.required],
      tipPrijave: [t?.tipPrijave ?? TipPrijave.PojedinacneKate, Validators.required],
      organizator: [t?.organizator ?? '', Validators.required],
      organizatorKlub: [t?.organizatorKlub ?? ''],
      email: [t?.email ?? '', [Validators.required, Validators.email]],
      kontaktTelefon: [t?.kontaktTelefon ?? '', Validators.required],
      opis: [t?.opis ?? ''],
      kontenzacija: [t?.kontenzacija ?? '']
    });
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.value;
    this.saved.emit({
      id: this.turnir?.id ?? 0,
      naziv: v.naziv,
      grad: v.grad,
      drzava: v.drzava,
      adresa: v.adresa || undefined,
      mestoOdrzavanja: v.mestoOdrzavanja,
      datumOdrzavanja: v.datumOdrzavanja,
      duzinaTrajanja: +v.duzinaTrajanja,
      datumPocetkaPrijave: v.datumPocetkaPrijave,
      datumZavrsetkaPrijave: v.datumZavrsetkaPrijave,
      tipPrijave: v.tipPrijave,
      organizator: v.organizator,
      organizatorKlub: v.organizatorKlub || undefined,
      email: v.email,
      kontaktTelefon: v.kontaktTelefon,
      opis: v.opis || undefined,
      kontenzacija: v.kontenzacija ? +v.kontenzacija : undefined
    });
  }

  private toDateString(d: string | Date): string {
    if (!d) return '';
    return new Date(d).toISOString().split('T')[0];
  }

  private toDateTimeString(d: string | Date): string {
    if (!d) return '';
    const s = new Date(d).toISOString();
    return s.slice(0, 16);
  }

  err(field: string): boolean {
    const c = this.form.get(field);
    return !!(c?.invalid && c?.touched);
  }
}
