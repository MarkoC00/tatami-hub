import { Component, input, output, ChangeDetectionStrategy } from '@angular/core';

import { MecZrebanja, MecTakmicar } from '../../../../core/models/mec-zrebanja.model';
import {
  imaDveNoge,
  meceviNoge,
  rundeZaNoge,
  meceviRunde,
  paroviMeceva,
  nadjiFinale,
  nadjiTreceMestoGrand,
  nadjiTreceMestoJednaNoga
} from '../../utils/zreb-utils';

interface BracketMec {
  mec: MecZrebanja;
  label: string;
}

@Component({
  selector: 'app-bracket',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  templateUrl: './bracket.component.html',
  styleUrl: './bracket.component.css',
})
export class BracketComponent {
  mecevi = input<MecZrebanja[]>([]);
  isAdmin = input(false);
  pobednikIzabran = output<{ mecId: number; pobednikId: number }>();

  // ── View helpers (delegate to zreb-utils for pure logic) ──

  get dveNoge(): boolean {
    return imaDveNoge(this.mecevi());
  }

  noga(n: number): MecZrebanja[] {
    return meceviNoge(this.mecevi(), n);
  }

  get runde1(): number[] {
    return rundeZaNoge(this.mecevi(), 1);
  }

  get runde2(): number[] {
    return rundeZaNoge(this.mecevi(), 2);
  }

  meceviRunde(noga: number, runda: number): MecZrebanja[] {
    return meceviRunde(this.mecevi(), noga, runda);
  }

  paroviMeceva(noga: number, runda: number): [MecZrebanja, MecZrebanja | null][] {
    return paroviMeceva(this.mecevi(), noga, runda);
  }

  get grandFinale(): MecZrebanja | null {
    return nadjiFinale(this.mecevi());
  }

  get treceMestoGrand(): MecZrebanja | null {
    return nadjiTreceMestoGrand(this.mecevi());
  }

  get treceMestoJednaNoga(): MecZrebanja | null {
    return nadjiTreceMestoJednaNoga(this.mecevi());
  }

  rundsLabel(runda: number, ukupnoRundi: number): string {
    const od = ukupnoRundi - runda;
    if (od === 0) return 'Finale';
    if (od === 1) return 'Polufinale';
    if (od === 2) return 'Četvrtfinale';
    return `Runda ${runda}`;
  }

  jeAktivan(mec: MecZrebanja): boolean {
    return (
      !mec.pobednik &&
      !mec.jeFinale &&
      ((mec.takmicar1 !== null && !mec.takmicar1JeBye) ||
        (mec.takmicar2 !== null && !mec.takmicar2JeBye))
    );
  }

  jePobednik(mec: MecZrebanja, t: MecTakmicar | null): boolean {
    return !!t && mec.pobednik?.prijavaId === t.prijavaId;
  }

  jeGubitnik(mec: MecZrebanja, t: MecTakmicar | null): boolean {
    return !!t && !!mec.pobednik && mec.pobednik.prijavaId !== t.prijavaId;
  }

  mozeBitiPobednik(mec: MecZrebanja, t: MecTakmicar | null): boolean {
    return this.isAdmin() && !mec.pobednik && !!t && !mec.takmicar1JeBye && !mec.takmicar2JeBye;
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
