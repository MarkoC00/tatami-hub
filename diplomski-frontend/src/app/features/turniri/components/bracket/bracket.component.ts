import { Component, Input, Output, EventEmitter, computed, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MecZrebanja, MecTakmicar } from '../../../../core/models/mec-zrebanja.model';

interface BracketMec {
  mec: MecZrebanja;
  label: string;
}

@Component({
  selector: 'app-bracket',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './bracket.component.html',
  styleUrl: './bracket.component.css'
})
export class BracketComponent {
  @Input() mecevi: MecZrebanja[] = [];
  @Input() isAdmin = false;
  @Output() pobednikIzabran = new EventEmitter<{ mecId: number; pobednikId: number }>();

  // ── View helpers ──────────────────────────────────────────

  get dveNoge(): boolean {
    return this.mecevi.some(m => m.noga === 2);
  }

  noga(n: number): MecZrebanja[] {
    return this.mecevi
      .filter(m => m.noga === n && !m.jeFinale && !m.jeTreceMesto)
      .sort((a, b) => a.runda - b.runda || a.brojMecaURundi - b.brojMecaURundi);
  }

  get runde1(): number[] {
    const maks = Math.max(...this.noga(1).map(m => m.runda), 0);
    return Array.from({ length: maks }, (_, i) => i + 1);
  }

  get runde2(): number[] {
    const maks = Math.max(...this.noga(2).map(m => m.runda), 0);
    return Array.from({ length: maks }, (_, i) => i + 1);
  }

  meceviRunde(noga: number, runda: number): MecZrebanja[] {
    return this.mecevi
      .filter(m => m.noga === noga && m.runda === runda && !m.jeFinale && !m.jeTreceMesto)
      .sort((a, b) => a.brojMecaURundi - b.brojMecaURundi);
  }

  paroviMeceva(noga: number, runda: number): [MecZrebanja, MecZrebanja | null][] {
    const mecevi = this.meceviRunde(noga, runda);
    const parovi: [MecZrebanja, MecZrebanja | null][] = [];
    for (let i = 0; i < mecevi.length; i += 2) {
      parovi.push([mecevi[i], mecevi[i + 1] ?? null]);
    }
    return parovi;
  }

  get grandFinale(): MecZrebanja | null {
    return this.mecevi.find(m => m.jeFinale) ?? null;
  }

  get treceMestoGrand(): MecZrebanja | null {
    return this.mecevi.find(m => m.jeTreceMesto && m.noga === null) ?? null;
  }

  get treceMestoJednaNoga(): MecZrebanja | null {
    return this.mecevi.find(m => m.jeTreceMesto && m.noga !== null) ?? null;
  }

  rundsLabel(runda: number, ukupnoRundi: number): string {
    const od = ukupnoRundi - runda;
    if (od === 0) return 'Finale';
    if (od === 1) return 'Polufinale';
    if (od === 2) return 'Četvrtfinale';
    return `Runda ${runda}`;
  }

  jeAktivan(mec: MecZrebanja): boolean {
    return !mec.pobednik && !mec.jeFinale &&
      ((mec.takmicar1 !== null && !mec.takmicar1JeBye) || (mec.takmicar2 !== null && !mec.takmicar2JeBye));
  }

  jePobednik(mec: MecZrebanja, t: MecTakmicar | null): boolean {
    return !!t && mec.pobednik?.prijavaId === t.prijavaId;
  }

  jeGubitnik(mec: MecZrebanja, t: MecTakmicar | null): boolean {
    return !!t && !!mec.pobednik && mec.pobednik.prijavaId !== t.prijavaId;
  }

  mozeBitiPobednik(mec: MecZrebanja, t: MecTakmicar | null): boolean {
    return this.isAdmin && !mec.pobednik && !!t && !mec.takmicar1JeBye && !mec.takmicar2JeBye;
  }

  odaberiPobednika(mec: MecZrebanja, t: MecTakmicar): void {
    if (!this.mozeBitiPobednik(mec, t)) return;
    this.pobednikIzabran.emit({ mecId: mec.id, pobednikId: t.prijavaId });
  }

  imeTakmicara(t: MecTakmicar | null, jeBye: boolean): string {
    if (jeBye) return 'BYE';
    if (!t) return '—';
    return `${t.ime} ${t.prezime}`;
  }
}
