import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Turnir, ITurnir } from '../../../../core/models/turnir.model';

@Component({
  selector: 'app-turnir-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './turnir-form.component.html',
  styleUrl: './turnir-form.component.css'
})
export class TurnirFormComponent implements OnInit {
  @Input() turnir?: Turnir;
  @Output() sacuvano = new EventEmitter<Partial<ITurnir>>();
  @Output() otkazano = new EventEmitter<void>();

  forma!: FormGroup;

  get rezimUredjivanja() { return !!this.turnir; }

  constructor(private fb: FormBuilder) {}

  ngOnInit(): void {
    const t = this.turnir;
    this.forma = this.fb.group({
      naziv: [t?.naziv ?? '', Validators.required],
      grad: [t?.grad ?? '', Validators.required],
      drzava: [t?.drzava ?? '', Validators.required],
      adresa: [t?.adresa ?? ''],
      mestoOdrzavanja: [t?.mestoOdrzavanja ?? '', Validators.required],
      datumOdrzavanja: [t ? this.formatDatum(t.datumOdrzavanja) : '', Validators.required],
      duzinaTrajanja: [t?.duzinaTrajanja ?? 1, [Validators.required, Validators.min(1)]],
      datumPocetkaPrijave: [t ? this.formatDatumVreme(t.datumPocetkaPrijave) : '', Validators.required],
      datumZavrsetkaPrijave: [t ? this.formatDatumVreme(t.datumZavrsetkaPrijave) : '', Validators.required],
      organizator: [t?.organizator ?? '', Validators.required],
      organizatorKlub: [t?.organizatorKlub ?? ''],
      email: [t?.email ?? '', [Validators.required, Validators.email]],
      kontaktTelefon: [t?.kontaktTelefon ?? '', Validators.required],
      opis: [t?.opis ?? ''],
      kontenzacija: [t?.kontenzacija ?? '']
    });
  }

  potvrdi(): void {
    if (this.forma.invalid) { this.forma.markAllAsTouched(); return; }
    const v = this.forma.value;
    this.sacuvano.emit({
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
      organizator: v.organizator,
      organizatorKlub: v.organizatorKlub || undefined,
      email: v.email,
      kontaktTelefon: v.kontaktTelefon,
      opis: v.opis || undefined,
      kontenzacija: v.kontenzacija ? +v.kontenzacija : undefined
    });
  }

  private formatDatum(d: string | Date): string {
    if (!d) return '';
    return new Date(d).toISOString().split('T')[0];
  }

  private formatDatumVreme(d: string | Date): string {
    if (!d) return '';
    const s = new Date(d).toISOString();
    return s.slice(0, 16);
  }

  jeNeispravno(polje: string): boolean {
    const c = this.forma.get(polje);
    return !!(c?.invalid && c?.touched);
  }
}
