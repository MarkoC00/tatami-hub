import { Component, input, output, OnInit, ChangeDetectionStrategy } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { Takmicar, Pol } from '../../../../core/models/takmicar.model';
import { IUzrasnaKategorija, Disciplina } from '../../../../core/models/sezona.model';
import { IEkipaKreiranje } from '../../../../core/models/ekipa.model';

// Wizard za registraciju ekipe (tim od 3 takmicara).
// Kata: dozvoljene polne kombinacije 3M, 3Z, 2M1Z, 2Z1M; vecinski pol je polni vid ekipe.
// Kumite: admin/klub bira pol unapred, svi clanovi moraju biti tog pola.
@Component({
  selector: 'app-ekipa-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [FormsModule],
  templateUrl: './ekipa-form.component.html',
  styleUrl: './ekipa-form.component.css',
})
export class EkipaFormComponent implements OnInit {
  tip = input.required<'kata' | 'kumite'>();
  takmicari = input<Takmicar[]>([]);
  uzrasneKategorije = input<IUzrasnaKategorija[]>([]);
  sacuvano = output<IEkipaKreiranje>();
  otkazano = output<void>();

  korak = 1; // 1=uzrast, 2=(kumite:pol), 3=clanovi, 4=naziv

  /** Koraci koje ovaj tip ekipe prolazi (kata preskače izbor pola). */
  get koraciPrikaz(): number[] {
    return this.tip() === 'kumite' ? [1, 2, 3, 4] : [1, 3, 4];
  }

  /** Redni broj trenutnog koraka za prikaz ("Korak 2/3"). */
  get redniKorak(): number {
    return this.koraciPrikaz.indexOf(this.korak) + 1;
  }
  uzrasnaKategorijaId: number | null = null;
  polKumite: Pol | null = null;
  izabraniIds: number[] = [];
  naziv = '';
  greska = '';

  Pol = Pol;

  ngOnInit(): void {}

  get disciplina(): Disciplina {
    return this.tip() === 'kata' ? Disciplina.Kate : Disciplina.Borbe;
  }

  get uzrasneZaDisciplinu(): IUzrasnaKategorija[] {
    return this.uzrasneKategorije().filter((u) => u.disciplina === this.disciplina);
  }

  get izabranaUzrast(): IUzrasnaKategorija | null {
    return this.uzrasneZaDisciplinu.find((u) => u.id === this.uzrasnaKategorijaId) ?? null;
  }

  get podobni(): Takmicar[] {
    const u = this.izabranaUzrast;
    if (!u) return [];
    return this.takmicari().filter((t) => {
      const god = new Date(t.datumRodjenja).getFullYear();
      const minOk = u.godisteMin == null || god >= u.godisteMin;
      const maxOk = u.godisteMax == null || god <= u.godisteMax;
      if (!minOk || !maxOk) return false;
      if (this.tip() === 'kumite' && this.polKumite != null && t.pol !== this.polKumite) return false;
      return true;
    });
  }

  preklopi(id: number): void {
    const idx = this.izabraniIds.indexOf(id);
    if (idx >= 0) this.izabraniIds.splice(idx, 1);
    else if (this.izabraniIds.length < 3) this.izabraniIds.push(id);
  }

  jeIzabran(id: number): boolean {
    return this.izabraniIds.includes(id);
  }

  get izabraniTakmicari(): Takmicar[] {
    return this.izabraniIds
      .map((id) => this.takmicari().find((t) => t.id === id))
      .filter((t): t is Takmicar => !!t);
  }

  get brM(): number {
    return this.izabraniTakmicari.filter((t) => t.pol === Pol.muski).length;
  }
  get brZ(): number {
    return this.izabraniTakmicari.filter((t) => t.pol === Pol.zenski).length;
  }

  get izvedeniPol(): Pol | null {
    if (this.tip() === 'kumite') return this.polKumite;
    if (this.izabraniTakmicari.length !== 3) return null;
    return this.brM >= 2 ? Pol.muski : Pol.zenski;
  }

  get kombinacijaOk(): boolean {
    if (this.izabraniTakmicari.length !== 3) return false;
    if (this.tip() === 'kumite') {
      return (
        this.polKumite != null && this.izabraniTakmicari.every((t) => t.pol === this.polKumite)
      );
    }
    // Kata: 3M, 3Z, 2M1Z, 2Z1M.
    return (
      (this.brM >= 1 && this.brZ >= 1 && (this.brM === 2 || this.brZ === 2)) ||
      this.brM === 3 ||
      this.brZ === 3
    );
  }

  napred(): void {
    this.greska = '';
    if (this.korak === 1) {
      if (this.uzrasnaKategorijaId == null) {
        this.greska = 'Odaberite uzrasnu kategoriju.';
        return;
      }
      this.korak = this.tip() === 'kumite' ? 2 : 3;
    } else if (this.korak === 2) {
      if (this.polKumite == null) {
        this.greska = 'Odaberite pol ekipe.';
        return;
      }
      this.korak = 3;
    } else if (this.korak === 3) {
      if (this.izabraniTakmicari.length !== 3) {
        this.greska = 'Izaberite tacno 3 clana.';
        return;
      }
      if (!this.kombinacijaOk) {
        this.greska =
          this.tip() === 'kumite'
            ? 'Svi clanovi kumite ekipe moraju biti istog pola.'
            : 'Dozvoljene kombinacije: 3M, 3Z, 2M+1Z ili 2Z+1M.';
        return;
      }
      this.korak = 4;
    }
  }

  nazad(): void {
    this.greska = '';
    if (this.korak === 4) this.korak = 3;
    else if (this.korak === 3) this.korak = this.tip() === 'kumite' ? 2 : 1;
    else if (this.korak === 2) this.korak = 1;
  }

  sacuvaj(): void {
    this.greska = '';
    const n = this.naziv.trim();
    if (!n) {
      this.greska = 'Naziv ekipe je obavezan.';
      return;
    }
    if (!this.uzrasnaKategorijaId || this.izabraniIds.length !== 3) return;
    const dto: IEkipaKreiranje = {
      naziv: n,
      uzrasnaKategorijaId: this.uzrasnaKategorijaId,
      pol: this.tip() === 'kumite' ? this.polKumite : this.izvedeniPol,
      takmicarIds: [...this.izabraniIds],
    };
    this.sacuvano.emit(dto);
  }

  otkazi(): void {
    this.otkazano.emit();
  }
}
