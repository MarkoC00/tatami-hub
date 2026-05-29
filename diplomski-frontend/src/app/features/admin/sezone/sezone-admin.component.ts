import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SezonaService } from '../../../core/services/sezona.service';
import { ToastService } from '../../../core/services/toast.service';
import { LoadingComponent } from '../../../shared/components/loading/loading.component';
import {
  ISezona, ISezonaKonfiguracija, IUzrasnaKategorija, ITezinskaKategorija, IKataKategorija,
  Disciplina, TipTakmicenja, Klasa, TezinskaKlasa, Pol
} from '../../../core/models/sezona.model';

type PodTab = 'uzrasne' | 'tezinske' | 'kata';

@Component({
  selector: 'app-sezone-admin',
  standalone: true,
  imports: [CommonModule, FormsModule, LoadingComponent],
  templateUrl: './sezone-admin.component.html',
  styleUrl: './sezone-admin.component.css'
})
export class SezoneAdminComponent implements OnInit {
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

  constructor(private servis: SezonaService, private toast: ToastService) {}

  ngOnInit(): void {
    this.ucitajSezone();
  }

  ucitajSezone(): void {
    this.ucitavanje = true;
    this.servis.uzmiSezone().subscribe({
      next: s => {
        this.sezone = s;
        this.ucitavanje = false;
        const aktivna = s.find(x => x.aktivna) ?? s[0];
        if (aktivna) this.izaberi(aktivna.id);
      },
      error: () => { this.ucitavanje = false; this.toast.show('Greška pri učitavanju sezona.', 'error'); }
    });
  }

  izaberi(sezonaId: number): void {
    this.ucitavanjeKonfig = true;
    this.servis.uzmiKonfiguraciju(sezonaId).subscribe({
      next: k => { this.konfig = k; this.ucitavanjeKonfig = false; },
      error: () => { this.ucitavanjeKonfig = false; this.toast.show('Greška pri učitavanju konfiguracije.', 'error'); }
    });
  }

  osveziKonfig(): void {
    if (this.konfig) this.izaberi(this.konfig.sezona.id);
  }

  kreirajSezonu(): void {
    const naziv = this.novaSezonaNaziv.trim();
    if (!naziv) return;
    this.servis.kreirajSezonu({ naziv, aktivna: false }).subscribe({
      next: () => { this.novaSezonaNaziv = ''; this.toast.show('Sezona je kreirana.', 'success'); this.ucitajSezone(); },
      error: () => this.toast.show('Greška pri kreiranju sezone.', 'error')
    });
  }

  aktiviraj(s: ISezona): void {
    this.servis.azurirajSezonu(s.id, { naziv: s.naziv, aktivna: true }).subscribe({
      next: () => { this.toast.show(`Sezona "${s.naziv}" je aktivna.`, 'success'); this.ucitajSezone(); },
      error: () => this.toast.show('Greška pri aktivaciji.', 'error')
    });
  }

  zapocniBrisanjeSezone(s: ISezona): void { this.potvrdaBrisanjaSezone = s; }
  otkaziBrisanjeSezone(): void { this.potvrdaBrisanjaSezone = null; }

  potvrdiBrisanjeSezone(): void {
    if (!this.potvrdaBrisanjaSezone) return;
    const id = this.potvrdaBrisanjaSezone.id;
    this.servis.obrisiSezonu(id).subscribe({
      next: () => {
        this.potvrdaBrisanjaSezone = null;
        if (this.konfig?.sezona.id === id) this.konfig = null;
        this.toast.show('Sezona je obrisana.', 'info');
        this.ucitajSezone();
      },
      error: () => { this.potvrdaBrisanjaSezone = null; this.toast.show('Greška pri brisanju sezone.', 'error'); }
    });
  }

  // ===== Uzrasne =====
  get uzrasneBorbe(): IUzrasnaKategorija[] {
    return (this.konfig?.uzrasneKategorije ?? []).filter(u => u.disciplina === Disciplina.Borbe);
  }
  get uzrasneKate(): IUzrasnaKategorija[] {
    return (this.konfig?.uzrasneKategorije ?? []).filter(u => u.disciplina === Disciplina.Kate);
  }

  uzrastNaziv(id: number): string {
    const u = this.konfig?.uzrasneKategorije.find(x => x.id === id);
    return u ? `${u.naziv} (${u.disciplina})` : '—';
  }

  dodajUzrasnu(): void {
    if (!this.konfig || !this.novaUzrasna.naziv.trim()) return;
    this.servis.dodajUzrasnu(this.konfig.sezona.id, { ...this.novaUzrasna }).subscribe({
      next: () => { this.novaUzrasna = this.praznaUzrasna(); this.toast.show('Uzrasna kategorija dodata.', 'success'); this.osveziKonfig(); },
      error: () => this.toast.show('Greška pri dodavanju.', 'error')
    });
  }

  popuniIzSablona(): void {
    if (!this.konfig) return;
    this.servis.popuniUzrasneIzSablona(this.konfig.sezona.id).subscribe({
      next: r => { this.toast.show(`Dodato ${r.dodato} kategorija iz šablona.`, 'success'); this.osveziKonfig(); },
      error: () => this.toast.show('Greška pri popunjavanju iz šablona.', 'error')
    });
  }

  obrisiUzrasnu(id: number): void {
    this.servis.obrisiUzrasnu(id).subscribe({
      next: () => { this.toast.show('Obrisano.', 'info'); this.osveziKonfig(); },
      error: (e) => this.toast.show(e?.error ?? 'Greška pri brisanju.', 'error')
    });
  }

  // ===== Tezinske =====
  get tezinske(): ITezinskaKategorija[] { return this.konfig?.tezinskeKategorije ?? []; }

  dodajTezinsku(): void {
    if (!this.konfig || !this.novaTezinska.uzrasnaKategorijaId || !this.novaTezinska.oznaka.trim()) {
      this.toast.show('Uzrast i oznaka su obavezni.', 'error');
      return;
    }
    this.servis.dodajTezinsku(this.konfig.sezona.id, { ...this.novaTezinska }).subscribe({
      next: () => { this.novaTezinska = this.praznaTezinska(); this.toast.show('Težinska kategorija dodata.', 'success'); this.osveziKonfig(); },
      error: () => this.toast.show('Greška pri dodavanju.', 'error')
    });
  }

  obrisiTezinsku(id: number): void {
    this.servis.obrisiTezinsku(id).subscribe({
      next: () => { this.toast.show('Obrisano.', 'info'); this.osveziKonfig(); },
      error: () => this.toast.show('Greška pri brisanju.', 'error')
    });
  }

  // ===== Kata =====
  get kata(): IKataKategorija[] { return this.konfig?.kataKategorije ?? []; }

  preklopiKlasu(k: Klasa): void {
    const i = this.novaKata.klase.indexOf(k);
    if (i >= 0) this.novaKata.klase.splice(i, 1);
    else this.novaKata.klase.push(k);
  }
  jeKlasaIzabrana(k: Klasa): boolean { return this.novaKata.klase.includes(k); }

  dodajKata(): void {
    if (!this.konfig || !this.novaKata.uzrasnaKategorijaId) {
      this.toast.show('Uzrast je obavezan.', 'error');
      return;
    }
    if (!this.novaKata.apsolutno && this.novaKata.klase.length === 0) {
      this.toast.show('Izaberi bar jednu klasu ili označi APS.', 'error');
      return;
    }
    this.servis.dodajKata(this.konfig.sezona.id, { ...this.novaKata, klase: [...this.novaKata.klase] }).subscribe({
      next: () => { this.novaKata = this.praznaKata(); this.toast.show('Kata kategorija dodata.', 'success'); this.osveziKonfig(); },
      error: () => this.toast.show('Greška pri dodavanju.', 'error')
    });
  }

  obrisiKata(id: number): void {
    this.servis.obrisiKata(id).subscribe({
      next: () => { this.toast.show('Obrisano.', 'info'); this.osveziKonfig(); },
      error: () => this.toast.show('Greška pri brisanju.', 'error')
    });
  }

  private praznaUzrasna() {
    return { naziv: '', disciplina: Disciplina.Borbe, godisteMin: null as number | null, godisteMax: null as number | null, redosled: 0 };
  }
  private praznaTezinska() {
    return { uzrasnaKategorijaId: 0, pol: Pol.muski, tipTakmicenja: TipTakmicenja.Prvenstvo, klasa: null as TezinskaKlasa | null, oznaka: '', granicaDo: null as number | null, redosled: 0 };
  }
  private praznaKata() {
    return { uzrasnaKategorijaId: 0, tipTakmicenja: TipTakmicenja.Prvenstvo, apsolutno: false, ekipno: false, klase: [] as Klasa[], redosled: 0 };
  }
}
