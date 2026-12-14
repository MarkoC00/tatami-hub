import {
  Component, OnInit, input, inject, ChangeDetectionStrategy, ChangeDetectorRef, DestroyRef
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';
import { Turnir, TipPrijave } from '../../../../../../core/models/turnir.model';
import { Takmicar } from '../../../../../../core/models/takmicar.model';
import { TurnirService } from '../../../../../../core/services/turnir.service';
import { TakmicarService } from '../../../../../../core/services/takmicar.service';
import { AuthService } from '../../../../../../core/services/auth.service';
import { ToastService } from '../../../../../../core/services/toast.service';
import { GreskaService } from '../../../../../../core/services/greska.service';
import { AlertComponent } from '../../../../../../shared/components/alert/alert.component';
import { filtrirajTakmicare } from '../../../../../../core/utils/pretraga-takmicara';
import { DostupneKategorije, IzborKategorija } from '../../../../../../core/models/dostupne-kategorije.model';

/** Jedna prijava kako je vraća GET /turniri/{id}/prijave (polja koja forma koristi). */
interface PrijavaRed {
  id: number;
  takmicarId: number;
  tipPrijave: string;
  ime: string;
  prezime: string;
  /** Izabrana kata kategorija (samo za PojedinacneKate; null kod starih prijava). */
  kataKategorijaId?: number | null;
  /** Izabrana težinska kategorija (samo za PojedinacneBorbe; null kod starih prijava). */
  tezinskaKategorijaId?: number | null;
  /** Oznaka izabrane kategorije, npr. "C", "APS", "-34". */
  kategorijaOznaka?: string | null;
}

/** Jedan takmičar sa svim svojim prijavama na turniru. */
export interface GrupaPrijava {
  takmicarId: number;
  ime: string;
  prezime: string;
  prijave: PrijavaRed[];
}

@Component({
  selector: 'app-prijava-forma',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [FormsModule, RouterLink, DecimalPipe, AlertComponent],
  templateUrl: './prijava-forma.component.html',
  styleUrl: './prijava-forma.component.css',
})
export class PrijavaFormaComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  private turnirService = inject(TurnirService);
  private takmicarService = inject(TakmicarService);
  public auth = inject(AuthService);
  private toast = inject(ToastService);
  private greskaServis = inject(GreskaService);

  turnir = input.required<Turnir>();

  mojeTakmicari: Takmicar[] = [];
  prijave: unknown[] = [];
  izabranTakmicarId: number | null = null;
  izabraneKategorije: TipPrijave[] = [];
  prijavljivanje = false;
  greskaPrijave = '';
  pretragaTakmicara = '';
  eligibilneKategorije: TipPrijave[] = [];
  ucitavanjeEligibilnih = false;
  /** Konkretne kata / težinske kategorije za izabranog takmičara (null = nisu učitane). */
  dostupne: DostupneKategorije | null = null;
  /** Izabrane kata kategorije (više izbora, npr. C klasa i APS). */
  izabraneKate: number[] = [];
  /** Izabrana težinska kategorija (tačno jedna). */
  izabranaTezinska: number | null = null;
  /** Izabrana ekipna kata kategorija (jedna; obično postoji samo jedna po uzrastu). */
  izabranaEkipnaKata: number | null = null;
  /** Dostupne kategorije nisu mogle da se učitaju — prijava ide bez izbora (automatski). */
  greskaDostupnih = false;

  sveKategorije = [
    { vrednost: TipPrijave.PojedinacneKate, oznaka: 'Pojedinačne Kate' },
    { vrednost: TipPrijave.PojedinacneBorbe, oznaka: 'Pojedinačne Borbe' },
    { vrednost: TipPrijave.EkipnoKate, oznaka: 'Ekipno Kate' },
    { vrednost: TipPrijave.EkipnoBorbe, oznaka: 'Ekipno Borbe' },
  ];

  ngOnInit(): void {
    this.ucitajPrijave();
    const klubId = this.auth.klubId();
    if (klubId) this.ucitajMojeTakmicara(klubId);
  }

  private ucitajMojeTakmicara(klubId: number): void {
    this.takmicarService.uzmiTakmicareZaKlub(klubId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: t => { this.mojeTakmicari = t; this.cdr.markForCheck(); },
        error: () => this.toast.show('Greška pri učitavanju takmičara.', 'error')
      });
  }

  ucitajPrijave(): void {
    this.turnirService.getPrijaveZaTurnir(this.turnir().id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: p => { this.prijave = p; this.cdr.markForCheck(); },
        error: () => this.toast.show('Greška pri učitavanju prijava.', 'error')
      });
  }

  priPromeniTakmicara(id: number): void {
    this.izabranTakmicarId = id;
    this.izabraneKategorije = [];
    this.greskaPrijave = '';
    this.pretragaTakmicara = '';
    this.eligibilneKategorije = [];
    this.ponistiIzborKategorija();
    this.ucitavanjeEligibilnih = true;
    const turnirId = this.turnir().id;
    forkJoin({
      eligibilne: this.turnirService.uzmiEligibilneKategorije(turnirId, id),
      // Ako izbor konkretnih kategorija ne uspe, prijava i dalje radi (automatska kategorija).
      dostupne: this.turnirService.uzmiDostupneKategorije(turnirId, id).pipe(
        catchError(() => { this.greskaDostupnih = true; return of(null); })
      ),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ eligibilne, dostupne }) => {
          this.eligibilneKategorije = eligibilne;
          this.dostupne = dostupne;
          this.ucitavanjeEligibilnih = false;
          this.cdr.markForCheck();
        },
        error: () => { this.ucitavanjeEligibilnih = false; this.cdr.markForCheck(); }
      });
  }

  private ponistiIzborKategorija(): void {
    this.dostupne = null;
    this.izabraneKate = [];
    this.izabranaTezinska = null;
    this.izabranaEkipnaKata = null;
    this.greskaDostupnih = false;
  }

  /** Najviše takmičara u listi ispod pretrage. */
  readonly maxPrikazanih = 20;

  /** Svi takmičari koji odgovaraju pretrazi (prazna pretraga = svi takmičari kluba). */
  private pronadjeniTakmicari(): Takmicar[] {
    return filtrirajTakmicare(this.mojeTakmicari, this.pretragaTakmicara);
  }

  /** Lista ispod pretrage: prvih 20 (ili svi, ako ih je manje). */
  filtriraniTakmicari(): Takmicar[] {
    return this.pronadjeniTakmicari().slice(0, this.maxPrikazanih);
  }

  ukupnoPronadjenih(): number {
    return this.pronadjeniTakmicari().length;
  }

  imeIzabranog(): string {
    const t = this.mojeTakmicari.find(x => x.id === this.izabranTakmicarId);
    return t ? `${t.ime} ${t.prezime}` : '';
  }

  otkaziIzbor(): void {
    this.izabranTakmicarId = null;
    this.eligibilneKategorije = [];
    this.izabraneKategorije = [];
    this.ponistiIzborKategorija();
  }

  jeEligibilna(tip: TipPrijave): boolean {
    return this.eligibilneKategorije.includes(tip);
  }

  private prijaveIzabranog(tipPrijave: TipPrijave): PrijavaRed[] {
    if (!this.izabranTakmicarId) return [];
    return (this.prijave as PrijavaRed[])
      .filter(p => p.takmicarId === this.izabranTakmicarId && p.tipPrijave === tipPrijave);
  }

  /**
   * Tip je "prijavljen" kad nema šta više da se doda. Kod kata takmičar može u više kategorija,
   * pa je prijavljen tek kad su sve dostupne kata kategorije već prijavljene
   * (ili postoji stara prijava bez izabrane kategorije).
   */
  jeKategorijaPrijavljena(tipPrijave: TipPrijave): boolean {
    const postojece = this.prijaveIzabranog(tipPrijave);
    if (postojece.length === 0) return false;
    if (tipPrijave !== TipPrijave.PojedinacneKate || !this.dostupne?.kate.length) return true;
    if (postojece.some(p => p.kataKategorijaId == null)) return true;
    return this.dostupne.kate.every(k => this.jeKataPrijavljena(k.id));
  }

  /** Da li je izabrani takmičar već prijavljen u ovu kata kategoriju. */
  jeKataPrijavljena(kataId: number): boolean {
    return this.prijaveIzabranog(TipPrijave.PojedinacneKate).some(p => p.kataKategorijaId === kataId);
  }

  jeKategorijaIzabrana(tipPrijave: TipPrijave): boolean {
    return this.izabraneKategorije.includes(tipPrijave);
  }

  preklopiKategoriju(tipPrijave: TipPrijave): void {
    const idx = this.izabraneKategorije.indexOf(tipPrijave);
    if (idx >= 0) {
      this.izabraneKategorije.splice(idx, 1);
      if (tipPrijave === TipPrijave.PojedinacneKate) this.izabraneKate = [];
      if (tipPrijave === TipPrijave.PojedinacneBorbe) this.izabranaTezinska = null;
      if (tipPrijave === TipPrijave.EkipnoKate) this.izabranaEkipnaKata = null;
      return;
    }
    this.izabraneKategorije.push(tipPrijave);
    // Jedina moguća opcija se bira sama; kod borbi se predlaže kategorija po težini.
    if (tipPrijave === TipPrijave.PojedinacneKate) {
      const slobodne = (this.dostupne?.kate ?? []).filter(k => !this.jeKataPrijavljena(k.id));
      if (slobodne.length === 1) this.izabraneKate = [slobodne[0].id];
    }
    if (tipPrijave === TipPrijave.PojedinacneBorbe) {
      const borbe = this.dostupne?.borbe ?? [];
      this.izabranaTezinska = (borbe.find(b => b.podrazumevana) ?? borbe[0])?.id ?? null;
    }
    if (tipPrijave === TipPrijave.EkipnoKate) {
      this.izabranaEkipnaKata = this.dostupne?.ekipnoKate?.[0]?.id ?? null;
    }
  }

  /** Kata kategorije se prikazuju kad je čekirano "Pojedinačne Kate" i postoje opcije. */
  prikaziIzborKata(): boolean {
    return this.jeKategorijaIzabrana(TipPrijave.PojedinacneKate) && !!this.dostupne?.kate.length;
  }

  prikaziIzborBorbi(): boolean {
    return this.jeKategorijaIzabrana(TipPrijave.PojedinacneBorbe) && !!this.dostupne?.borbe.length;
  }

  jeKataIzabrana(kataId: number): boolean {
    return this.izabraneKate.includes(kataId);
  }

  preklopiKatu(kataId: number): void {
    if (this.jeKataPrijavljena(kataId)) return;
    this.izabraneKate = this.jeKataIzabrana(kataId)
      ? this.izabraneKate.filter(id => id !== kataId)
      : [...this.izabraneKate, kataId];
  }

  izaberiTezinsku(id: number): void {
    this.izabranaTezinska = id;
  }

  izaberiEkipnuKatu(id: number): void {
    this.izabranaEkipnaKata = id;
  }

  prikaziIzborEkipnihKata(): boolean {
    return this.jeKategorijaIzabrana(TipPrijave.EkipnoKate) && !!this.dostupne?.ekipnoKate?.length;
  }

  /** Dugme "Prijavi" je aktivno tek kad su izabrane i konkretne kategorije gde se biraju. */
  mozePrijaviti(): boolean {
    if (!this.izabranTakmicarId || this.izabraneKategorije.length === 0 || this.prijavljivanje) return false;
    if (this.prikaziIzborKata() && this.izabraneKate.length === 0) return false;
    if (this.prikaziIzborBorbi() && this.izabranaTezinska == null) return false;
    if (this.prikaziIzborEkipnihKata() && this.izabranaEkipnaKata == null) return false;
    return true;
  }

  private izborZaSlanje(): IzborKategorija {
    const izbor: IzborKategorija = {};
    if (this.prikaziIzborKata()) izbor.kataKategorijeIds = [...this.izabraneKate];
    if (this.prikaziIzborBorbi() && this.izabranaTezinska != null) izbor.tezinskaKategorijaId = this.izabranaTezinska;
    if (this.prikaziIzborEkipnihKata() && this.izabranaEkipnaKata != null) izbor.ekipnaKataKategorijaId = this.izabranaEkipnaKata;
    return izbor;
  }

  takmicarPotpunoPrijavljen(id: number): boolean {
    const tipovi = (this.prijave as { takmicarId: number; tipPrijave: string }[])
      .filter(p => p.takmicarId === id).map(p => p.tipPrijave);
    return this.sveKategorije.every(k => tipovi.includes(k.vrednost));
  }

  /**
   * Prijave grupisane po takmičaru: jedna kartica po takmičaru, a u njoj sve njegove kategorije
   * (redosledom: Ind. Kate, Ind. Borbe, Ekip. Kate, Ekip. Borbe). Kartice idu redom prve prijave.
   */
  grupisanePrijave(): GrupaPrijava[] {
    const redosled = this.sveKategorije.map(k => k.vrednost as string);
    const grupe = new Map<number, GrupaPrijava>();
    for (const p of this.prijave as PrijavaRed[]) {
      let g = grupe.get(p.takmicarId);
      if (!g) {
        g = { takmicarId: p.takmicarId, ime: p.ime, prezime: p.prezime, prijave: [] };
        grupe.set(p.takmicarId, g);
      }
      g.prijave.push(p);
    }
    for (const g of grupe.values()) {
      g.prijave.sort((a, b) => redosled.indexOf(a.tipPrijave) - redosled.indexOf(b.tipPrijave));
    }
    return [...grupe.values()];
  }

  mojaPrijava(p: { takmicarId: number }): boolean {
    const klubId = this.auth.klubId();
    const takmicar = this.mojeTakmicari.find(t => t.id === p.takmicarId);
    return !!(takmicar && klubId && takmicar.klubId === klubId) || this.auth.jeAdmin();
  }

  oznakaTipaPrijave(tip: string): string {
    const mapa: Record<string, string> = {
      PojedinacneKate: 'Ind. Kate', PojedinacneBorbe: 'Ind. Borbe',
      EkipnoKate: 'Ekip. Kate', EkipnoBorbe: 'Ekip. Borbe'
    };
    return mapa[tip] ?? tip;
  }

  /** Oznaka u kartici prijavljenih, npr. "Ind. Kate · C" ili "Ind. Borbe · -34". */
  oznakaPrijave(p: PrijavaRed): string {
    const tip = this.oznakaTipaPrijave(p.tipPrijave);
    // Ekipne kate imaju oznaku "Ekipno" — ne ponavlja se uz "Ekip. Kate".
    const pojedinacna = p.tipPrijave === TipPrijave.PojedinacneKate || p.tipPrijave === TipPrijave.PojedinacneBorbe;
    return pojedinacna && p.kategorijaOznaka ? `${tip} · ${p.kategorijaOznaka}` : tip;
  }

  prijaviSe(): void {
    if (!this.mozePrijaviti()) return;
    this.prijavljivanje = true;
    this.greskaPrijave = '';
    this.turnirService.prijaviTakmicara(this.turnir().id, this.izabranTakmicarId!, this.izabraneKategorije, this.izborZaSlanje())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.prijavljivanje = false;
          this.izabranTakmicarId = null;
          this.izabraneKategorije = [];
          this.ponistiIzborKategorija();
          this.toast.show('Takmičar je uspešno prijavljen!', 'success');
          this.ucitajPrijave();
          this.cdr.markForCheck();
        },
        error: err => {
          this.prijavljivanje = false;
          this.greskaPrijave = this.greskaServis.izvuciPoruku(err, 'Greška pri prijavi.');
          this.cdr.markForCheck();
        }
      });
  }

  obrisiPrijavu(prijavaId: number): void {
    if (!confirm('Ukloniti prijavu? Možeš se ponovo prijaviti za ispravan tip.')) return;
    this.turnirService.obrisiPrijavu(prijavaId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => { this.toast.show('Prijava uklonjena.', 'info'); this.ucitajPrijave(); },
        error: () => this.toast.show('Greška pri uklanjanju prijave.', 'error')
      });
  }
}
