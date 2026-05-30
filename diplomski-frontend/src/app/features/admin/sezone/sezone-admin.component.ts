import { Component, OnInit, DestroyRef, inject, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { FormsModule } from '@angular/forms';
import { SezonaService } from '../../../core/services/sezona.service';
import { ToastService } from '../../../core/services/toast.service';
import { GreskaService } from '../../../core/services/greska.service';
import { LoadingComponent } from '../../../shared/components/loading/loading.component';
import {
  ISezona,
  ISezonaKonfiguracija,
  IUzrasnaKategorija,
  ITezinskaKategorija,
  IKataKategorija,
  Disciplina,
  TipTakmicenja,
  Klasa,
  TezinskaKlasa,
  Pol,
} from '../../../core/models/sezona.model';

type PodTab = 'uzrasne' | 'tezinske' | 'kata';

@Component({
  selector: 'app-sezone-admin',
  standalone: true,
  imports: [FormsModule, LoadingComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './sezone-admin.component.html',
  styleUrl: './sezone-admin.component.css',
})
export class SezoneAdminComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  Disciplina = Disciplina;
  TipTakmicenja = TipTakmicenja;
  Klasa = Klasa;
  TezinskaKlasa = TezinskaKlasa;
  Pol = Pol;
  disciplineList = Object.values(Disciplina);
  tipoviList = Object.values(TipTakmicenja);
  klaseList = Object.values(Klasa);
  tezinskeKlaseList = Object.values(TezinskaKlasa);
  poloviList = Object.values(Pol);

  sezone: ISezona[] = [];
  konfig: ISezonaKonfiguracija | null = null;
  ucitavanje = false;
  ucitavanjeKonfig = false;
  podTab: PodTab = 'uzrasne';

  novaSezonaNaziv = '';

  novaUzrasna = this.praznaUzrasna();
  novaTezinska = this.praznaTezinska();
  novaKata = this.praznaKata();

  potvrdaBrisanjaSezone: ISezona | null = null;

  constructor(
    private servis: SezonaService,
    private toast: ToastService,
    private greska: GreskaService,
  ) {}

  ngOnInit(): void {
    this.ucitajSezone();
  }

  ucitajSezone(): void {
    this.ucitavanje = true;
    this.servis
      .uzmiSezone()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (s) => {
          this.sezone = s;
          this.ucitavanje = false;
          const aktivna = s.find((x) => x.aktivna) ?? s[0];
          if (aktivna) this.izaberi(aktivna.id);
          this.cdr.markForCheck();
        },
        error: () => {
          this.ucitavanje = false;
          this.toast.show('Greška pri učitavanju sezona.', 'error');
        },
      });
  }

  izaberi(sezonaId: number): void {
    this.ucitavanjeKonfig = true;
    this.servis
      .uzmiKonfiguraciju(sezonaId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (k) => {
          this.konfig = k;
          this.ucitavanjeKonfig = false;
          this.cdr.markForCheck();
        },
        error: () => {
          this.ucitavanjeKonfig = false;
          this.toast.show('Greška pri učitavanju konfiguracije.', 'error');
        },
      });
  }

  osveziKonfig(): void {
    if (this.konfig) this.izaberi(this.konfig.sezona.id);
  }

  kreirajSezonu(): void {
    const naziv = this.novaSezonaNaziv.trim();
    if (!naziv) return;
    this.servis
      .kreirajSezonu({ naziv, aktivna: false })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.novaSezonaNaziv = '';
          this.toast.show('Sezona je kreirana.', 'success');
          this.ucitajSezone();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri kreiranju sezone.', 'error'),
      });
  }

  aktiviraj(s: ISezona): void {
    this.servis
      .azurirajSezonu(s.id, { naziv: s.naziv, aktivna: true })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.toast.show(`Sezona "${s.naziv}" je aktivna.`, 'success');
          this.ucitajSezone();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri aktivaciji.', 'error'),
      });
  }

  zapocniBrisanjeSezone(s: ISezona): void {
    this.potvrdaBrisanjaSezone = s;
  }
  otkaziBrisanjeSezone(): void {
    this.potvrdaBrisanjaSezone = null;
  }

  potvrdiBrisanjeSezone(): void {
    if (!this.potvrdaBrisanjaSezone) return;
    const id = this.potvrdaBrisanjaSezone.id;
    this.servis
      .obrisiSezonu(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.potvrdaBrisanjaSezone = null;
          if (this.konfig?.sezona.id === id) this.konfig = null;
          this.toast.show('Sezona je obrisana.', 'info');
          this.ucitajSezone();
          this.cdr.markForCheck();
        },
        error: () => {
          this.potvrdaBrisanjaSezone = null;
          this.toast.show('Greška pri brisanju sezone.', 'error');
        },
      });
  }

  // ===== Uzrasne =====
  get uzrasneBorbe(): IUzrasnaKategorija[] {
    return (this.konfig?.uzrasneKategorije ?? []).filter((u) => u.disciplina === Disciplina.Borbe);
  }
  get uzrasneKate(): IUzrasnaKategorija[] {
    return (this.konfig?.uzrasneKategorije ?? []).filter((u) => u.disciplina === Disciplina.Kate);
  }

  uzrastNaziv(id: number): string {
    const u = this.konfig?.uzrasneKategorije.find((x) => x.id === id);
    return u ? `${u.naziv} (${u.disciplina})` : '—';
  }

  dodajUzrasnu(): void {
    if (!this.konfig || !this.novaUzrasna.naziv.trim()) return;
    this.servis
      .dodajUzrasnu(this.konfig.sezona.id, { ...this.novaUzrasna })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.novaUzrasna = this.praznaUzrasna();
          this.toast.show('Uzrasna kategorija dodata.', 'success');
          this.osveziKonfig();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri dodavanju.', 'error'),
      });
  }

  popuniIzSablona(): void {
    if (!this.konfig) return;
    this.servis
      .popuniUzrasneIzSablona(this.konfig.sezona.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (r) => {
          this.toast.show(`Dodato ${r.dodato} kategorija iz šablona.`, 'success');
          this.osveziKonfig();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri popunjavanju iz šablona.', 'error'),
      });
  }

  obrisiUzrasnu(id: number): void {
    this.servis
      .obrisiUzrasnu(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.toast.show('Obrisano.', 'info');
          this.osveziKonfig();
          this.cdr.markForCheck();
        },
        error: (e) => this.toast.show(this.greska.izvuciPoruku(e, 'Greška pri brisanju.'), 'error'),
      });
  }

  // ===== Tezinske =====
  get tezinske(): ITezinskaKategorija[] {
    return this.konfig?.tezinskeKategorije ?? [];
  }

  dodajTezinsku(): void {
    if (
      !this.konfig ||
      !this.novaTezinska.uzrasnaKategorijaId ||
      !this.novaTezinska.oznaka.trim()
    ) {
      this.toast.show('Uzrast i oznaka su obavezni.', 'error');
      return;
    }
    this.servis
      .dodajTezinsku(this.konfig.sezona.id, { ...this.novaTezinska })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.novaTezinska = this.praznaTezinska();
          this.toast.show('Težinska kategorija dodata.', 'success');
          this.osveziKonfig();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri dodavanju.', 'error'),
      });
  }

  obrisiTezinsku(id: number): void {
    this.servis
      .obrisiTezinsku(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.toast.show('Obrisano.', 'info');
          this.osveziKonfig();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri brisanju.', 'error'),
      });
  }

  // ===== Kata =====
  get kata(): IKataKategorija[] {
    return this.konfig?.kataKategorije ?? [];
  }

  preklopiKlasu(k: Klasa): void {
    const i = this.novaKata.klase.indexOf(k);
    if (i >= 0) this.novaKata.klase.splice(i, 1);
    else this.novaKata.klase.push(k);
  }
  jeKlasaIzabrana(k: Klasa): boolean {
    return this.novaKata.klase.includes(k);
  }

  dodajKata(): void {
    if (!this.konfig || !this.novaKata.uzrasnaKategorijaId) {
      this.toast.show('Uzrast je obavezan.', 'error');
      return;
    }
    if (!this.novaKata.apsolutno && this.novaKata.klase.length === 0) {
      this.toast.show('Izaberi bar jednu klasu ili označi APS.', 'error');
      return;
    }
    this.servis
      .dodajKata(this.konfig.sezona.id, { ...this.novaKata, klase: [...this.novaKata.klase] })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.novaKata = this.praznaKata();
          this.toast.show('Kata kategorija dodata.', 'success');
          this.osveziKonfig();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri dodavanju.', 'error'),
      });
  }

  obrisiKata(id: number): void {
    this.servis
      .obrisiKata(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.toast.show('Obrisano.', 'info');
          this.osveziKonfig();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri brisanju.', 'error'),
      });
  }

  private praznaUzrasna() {
    return {
      naziv: '',
      disciplina: Disciplina.Borbe,
      godisteMin: null as number | null,
      godisteMax: null as number | null,
      redosled: 0,
    };
  }
  private praznaTezinska() {
    return {
      uzrasnaKategorijaId: 0,
      pol: Pol.muski,
      tipTakmicenja: TipTakmicenja.Prvenstvo,
      klasa: null as TezinskaKlasa | null,
      oznaka: '',
      granicaDo: null as number | null,
      redosled: 0,
    };
  }
  private praznaKata() {
    return {
      uzrasnaKategorijaId: 0,
      tipTakmicenja: TipTakmicenja.Prvenstvo,
      apsolutno: false,
      ekipno: false,
      klase: [] as Klasa[],
      redosled: 0,
    };
  }
}
