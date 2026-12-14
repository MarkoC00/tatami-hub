import { Component, OnInit, DestroyRef, inject, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, forkJoin, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';

import { FormsModule } from '@angular/forms';
import { SezonaService } from '../../../core/services/sezona.service';
import { ToastService } from '../../../core/services/toast.service';
import { GreskaService } from '../../../core/services/greska.service';
import { LoadingComponent } from '../../../shared/components/loading/loading.component';
import { AutoFokusDirective } from '../../../shared/directives/auto-fokus.directive';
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

/** Vrsta reda u tabelama kategorija (ista imena kao pod-tabovi). */
export type TipReda = PodTab;
type RedKategorije = IUzrasnaKategorija | ITezinskaKategorija | IKataKategorija;

/** Ćelije koje mogu da se menjaju: naziv ćelije → polja modela koja ona menja. */
const POLJA_CELIJA: Record<TipReda, Record<string, string[]>> = {
  uzrasne: { naziv: ['naziv'], godista: ['godisteMin', 'godisteMax'] },
  tezinske: {
    uzrast: ['uzrasnaKategorijaId'],
    pol: ['pol'],
    tip: ['tipTakmicenja'],
    klasa: ['klasa'],
    oznaka: ['oznaka'],
    granica: ['granicaDo'],
  },
  kata: {
    uzrast: ['uzrasnaKategorijaId'],
    tip: ['tipTakmicenja'],
    klase: ['klase'],
    aps: ['apsolutno'],
    ekipno: ['ekipno'],
  },
};

@Component({
  selector: 'app-sezone-admin',
  standalone: true,
  imports: [FormsModule, LoadingComponent, AutoFokusDirective],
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

  // ===== Izmena kategorija direktno u tabeli =====
  /** Nesačuvane izmene: id reda → kopija reda sa novim vrednostima. */
  izmeneUzrasne = new Map<number, IUzrasnaKategorija>();
  izmeneTezinske = new Map<number, ITezinskaKategorija>();
  izmeneKata = new Map<number, IKataKategorija>();
  /** Ćelija u kojoj je trenutno otvoren input. */
  aktivnaCelija: { tip: TipReda; id: number; polje: string } | null = null;
  cuvanjeIzmena = false;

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
          this.cdr.markForCheck();
        },
      });
  }

  /** Klik na sezonu: pita za potvrdu ako postoje nesačuvane izmene kategorija. */
  promeniSezonu(sezonaId: number): void {
    if (this.konfig?.sezona.id === sezonaId) return;
    if (this.brojIzmena > 0 && !confirm('Imate nesačuvane izmene kategorija. Odbaciti ih?')) return;
    this.izaberi(sezonaId);
  }

  izaberi(sezonaId: number): void {
    if (this.konfig && this.konfig.sezona.id !== sezonaId) this.ponistiIzmene();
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
          this.cdr.markForCheck();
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
          this.cdr.markForCheck();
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

  obrisiUzrasnu(id: number): void {
    this.servis
      .obrisiUzrasnu(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.izmeneUzrasne.delete(id);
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
          this.izmeneTezinske.delete(id);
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
          this.izmeneKata.delete(id);
          this.toast.show('Obrisano.', 'info');
          this.osveziKonfig();
          this.cdr.markForCheck();
        },
        error: () => this.toast.show('Greška pri brisanju.', 'error'),
      });
  }

  // ===== Izmena kategorija u tabeli =====

  private mapaIzmena(tip: TipReda): Map<number, RedKategorije> {
    if (tip === 'uzrasne') return this.izmeneUzrasne as Map<number, RedKategorije>;
    if (tip === 'tezinske') return this.izmeneTezinske as Map<number, RedKategorije>;
    return this.izmeneKata as Map<number, RedKategorije>;
  }

  private originali(tip: TipReda): RedKategorije[] {
    if (tip === 'uzrasne') return this.konfig?.uzrasneKategorije ?? [];
    if (tip === 'tezinske') return this.tezinske;
    return this.kata;
  }

  /** Vrednost polja svedena na oblik pogodan za poređenje (null, sortirane liste). */
  private static normalizuj(v: unknown): unknown {
    if (v === undefined || v === '') return null;
    if (Array.isArray(v)) return [...v].sort().join(',');
    return v;
  }

  private static vrednost(red: RedKategorije, polje: string): unknown {
    return (red as unknown as Record<string, unknown>)[polje];
  }

  /** Otvara input u kliknutoj ćeliji; pravi kopiju reda ako je još nema. */
  zapocniIzmenu(tip: TipReda, red: RedKategorije, polje: string): void {
    if (this.cuvanjeIzmena) return;
    const mapa = this.mapaIzmena(tip);
    if (!mapa.has(red.id)) mapa.set(red.id, structuredClone(red));
    this.aktivnaCelija = { tip, id: red.id, polje };
  }

  jeAktivna(tip: TipReda, id: number, polje: string): boolean {
    const a = this.aktivnaCelija;
    return !!a && a.tip === tip && a.id === id && a.polje === polje;
  }

  /** Da li se vrednost ćelije razlikuje od sačuvane. */
  razlikujeSe(tip: TipReda, red: RedKategorije, polje: string): boolean {
    const nacrt = this.mapaIzmena(tip).get(red.id);
    if (!nacrt) return false;
    return POLJA_CELIJA[tip][polje].some(
      (p) =>
        SezoneAdminComponent.normalizuj(SezoneAdminComponent.vrednost(red, p)) !==
        SezoneAdminComponent.normalizuj(SezoneAdminComponent.vrednost(nacrt, p)),
    );
  }

  private redIzmenjen(tip: TipReda, red: RedKategorije): boolean {
    return Object.keys(POLJA_CELIJA[tip]).some((polje) => this.razlikujeSe(tip, red, polje));
  }

  /** Ćelija je input dok je aktivna ili dok ima nesačuvanu izmenu. */
  prikaziInput(tip: TipReda, red: RedKategorije, polje: string): boolean {
    return (
      this.mapaIzmena(tip).has(red.id) &&
      (this.jeAktivna(tip, red.id, polje) || this.razlikujeSe(tip, red, polje))
    );
  }

  /** Zatvara aktivnu ćeliju; kopija reda bez stvarnih izmena se odbacuje. */
  zavrsiIzmenu(): void {
    const a = this.aktivnaCelija;
    this.aktivnaCelija = null;
    if (!a) return;
    const original = this.originali(a.tip).find((r) => r.id === a.id);
    if (!original || !this.redIzmenjen(a.tip, original)) this.mapaIzmena(a.tip).delete(a.id);
  }

  /** Fokus je napustio ćeliju (ne računa se prelazak između inputa iste ćelije). */
  naIzlazIzCelije(dogadjaj: FocusEvent): void {
    const celija = dogadjaj.currentTarget as HTMLElement;
    const sledeci = dogadjaj.relatedTarget as Node | null;
    if (sledeci && celija.contains(sledeci)) return;
    this.zavrsiIzmenu();
  }

  /** Enter potvrđuje ćeliju, Escape vraća njenu sačuvanu vrednost. */
  naTasterUCeliji(dogadjaj: KeyboardEvent, tip: TipReda, red: RedKategorije, polje: string): void {
    if (dogadjaj.key === 'Enter') {
      dogadjaj.preventDefault();
      this.zavrsiIzmenu();
    } else if (dogadjaj.key === 'Escape') {
      const nacrt = this.mapaIzmena(tip).get(red.id);
      if (nacrt) {
        for (const p of POLJA_CELIJA[tip][polje]) {
          (nacrt as unknown as Record<string, unknown>)[p] = structuredClone(
            SezoneAdminComponent.vrednost(red, p),
          );
        }
      }
      this.zavrsiIzmenu();
    }
  }

  preklopiKlasuNacrta(nacrt: IKataKategorija, k: Klasa): void {
    const i = nacrt.klase.indexOf(k);
    if (i >= 0) nacrt.klase.splice(i, 1);
    else nacrt.klase.push(k);
  }

  /** Svi redovi koji stvarno imaju izmenu, iz sva tri taba. */
  private izmenjeniRedovi(): { tip: TipReda; original: RedKategorije; nacrt: RedKategorije }[] {
    const rezultat: { tip: TipReda; original: RedKategorije; nacrt: RedKategorije }[] = [];
    for (const tip of ['uzrasne', 'tezinske', 'kata'] as TipReda[]) {
      for (const [id, nacrt] of this.mapaIzmena(tip)) {
        const original = this.originali(tip).find((r) => r.id === id);
        if (original && this.redIzmenjen(tip, original)) rezultat.push({ tip, original, nacrt });
      }
    }
    return rezultat;
  }

  get brojIzmena(): number {
    return this.izmenjeniRedovi().length;
  }

  /** "1 nesačuvana izmena", "3 nesačuvane izmene", "5 nesačuvanih izmena". */
  get tekstBrojaIzmena(): string {
    const n = this.brojIzmena;
    const d = n % 10;
    const dd = n % 100;
    if (d === 1 && dd !== 11) return `${n} nesačuvana izmena`;
    if (d >= 2 && d <= 4 && (dd < 12 || dd > 14)) return `${n} nesačuvane izmene`;
    return `${n} nesačuvanih izmena`;
  }

  /** Greška u vrednosti ćelije, ili null ako je vrednost ispravna. */
  greskaPolja(tip: TipReda, nacrt: RedKategorije | undefined, polje: string): string | null {
    if (!nacrt) return null;
    if (tip === 'uzrasne') {
      const u = nacrt as IUzrasnaKategorija;
      if (polje === 'naziv' && !u.naziv?.trim()) return 'Naziv je obavezan.';
      if (polje === 'godista') {
        const ispravno = (g: number | null | undefined) =>
          g == null || (Number.isInteger(g) && g >= 1900 && g <= 2100);
        if (!ispravno(u.godisteMin) || !ispravno(u.godisteMax))
          return 'Godište mora biti četvorocifren broj (1900–2100).';
        if (u.godisteMin != null && u.godisteMax != null && u.godisteMin > u.godisteMax)
          return 'Godište „od“ ne sme biti veće od godišta „do“.';
      }
    } else if (tip === 'tezinske') {
      const t = nacrt as ITezinskaKategorija;
      if (polje === 'uzrast' && !t.uzrasnaKategorijaId) return 'Uzrast je obavezan.';
      if (polje === 'oznaka' && !t.oznaka?.trim()) return 'Oznaka je obavezna.';
      if (polje === 'granica' && t.granicaDo != null && !(t.granicaDo > 0))
        return 'Granica (kg) mora biti veća od 0.';
    } else {
      const k = nacrt as IKataKategorija;
      if (polje === 'uzrast' && !k.uzrasnaKategorijaId) return 'Uzrast je obavezan.';
      if ((polje === 'klase' || polje === 'aps') && !k.apsolutno && k.klase.length === 0)
        return 'Izaberi bar jednu klasu ili označi APS.';
    }
    return null;
  }

  private opisReda(tip: TipReda, red: RedKategorije): string {
    if (tip === 'uzrasne') return (red as IUzrasnaKategorija).naziv;
    const r = red as ITezinskaKategorija | IKataKategorija;
    return `${this.uzrastNaziv(r.uzrasnaKategorijaId)} ${r.oznaka}`;
  }

  /** Prva greška među izmenjenim redovima (dugme "Sačuvaj" je tada onemogućeno). */
  get prvaGreskaIzmena(): string | null {
    for (const { tip, original, nacrt } of this.izmenjeniRedovi()) {
      for (const polje of Object.keys(POLJA_CELIJA[tip])) {
        const g = this.greskaPolja(tip, nacrt, polje);
        if (g) return `${this.opisReda(tip, original)}: ${g}`;
      }
    }
    return null;
  }

  ponistiIzmene(): void {
    this.izmeneUzrasne.clear();
    this.izmeneTezinske.clear();
    this.izmeneKata.clear();
    this.aktivnaCelija = null;
  }

  /** Šalje PUT za svaki izmenjen red (ceo red, jer backend prepisuje sva polja). */
  sacuvajIzmene(): void {
    const redovi = this.izmenjeniRedovi();
    if (redovi.length === 0 || this.prvaGreskaIzmena) return;
    this.aktivnaCelija = null;
    this.cuvanjeIzmena = true;

    const zahtevi = redovi.map(({ tip, nacrt }) => {
      let poziv: Observable<unknown>;
      if (tip === 'uzrasne') {
        const u = nacrt as IUzrasnaKategorija;
        poziv = this.servis.azurirajUzrasnu(u.id, { ...u, naziv: u.naziv.trim() });
      } else if (tip === 'tezinske') {
        const t = nacrt as ITezinskaKategorija;
        poziv = this.servis.azurirajTezinsku(t.id, { ...t, oznaka: t.oznaka.trim() });
      } else {
        const k = nacrt as IKataKategorija;
        poziv = this.servis.azurirajKata(k.id, { ...k, klase: [...k.klase] });
      }
      return poziv.pipe(
        map(() => ({ tip, id: nacrt.id, greska: null as unknown })),
        catchError((greska: unknown) => of({ tip, id: nacrt.id, greska })),
      );
    });

    forkJoin(zahtevi)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((rezultati) => {
        const uspesni = rezultati.filter((r) => r.greska === null);
        const neuspesni = rezultati.filter((r) => r.greska !== null);
        uspesni.forEach((r) => this.mapaIzmena(r.tip).delete(r.id));
        this.cuvanjeIzmena = false;
        if (neuspesni.length === 0) {
          this.toast.show(`Izmene su sačuvane (${uspesni.length}).`, 'success');
        } else {
          const poruka = this.greska.izvuciPoruku(neuspesni[0].greska, 'Greška pri čuvanju.');
          this.toast.show(
            `Nije sačuvano ${neuspesni.length} od ${rezultati.length} izmena. ${poruka}`,
            'error',
          );
        }
        this.osveziKonfig();
        this.cdr.markForCheck();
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
