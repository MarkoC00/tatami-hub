import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TurnirService } from '../../core/services/turnir.service';
import { KlubService } from '../../core/services/klub.service';
import { ToastService } from '../../core/services/toast.service';
import { LoadingComponent } from '../../shared/components/loading/loading.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { Turnir, StatusTurnira } from '../../core/models/turnir.model';
import { Klub } from '../../core/models/klub.model';
import { SezoneAdminComponent } from './sezone/sezone-admin.component';
import { OrganizatoriAdminComponent } from './organizatori/organizatori-admin.component';

type Tab = 'zahtevi' | 'turniri' | 'klubovi' | 'sezone' | 'organizatori';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, LoadingComponent, AlertComponent, SezoneAdminComponent, OrganizatoriAdminComponent],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.css'
})
export class AdminComponent implements OnInit {
  aktivniTab: Tab = 'zahtevi';
  StatusTurnira = StatusTurnira;

  zahtevi: Turnir[] = [];
  ucitavanjeZahteva = false;
  greskaZahteva = '';
  potvrdaAkcije: { id: number; akcija: 'odobri' | 'odbij' } | null = null;
  akcijaUToku = false;

  aktivniTurniri: Turnir[] = [];
  ucitavanjeTurnira = false;
  greskaTurnira = '';
  potvrdaZreba: { id: number; naziv: string; akcija: 'generisi' | 'obrisi' } | null = null;
  zrebAkcijaUToku = false;

  mapaZrebova: Record<number, string | null> = {};
  ucitavanjeStatusaZreba = false;

  potvrdaPokreni: { id: number; naziv: string } | null = null;
  pokreniAkcijaUToku = false;

  klubovi: Klub[] = [];
  ucitavanjeKlubova = false;
  greskaKlubova = '';
  potvrdaBrisanjaKluba: { id: number; naziv: string } | null = null;
  brisanjeKlubaUToku = false;

  constructor(
    private turnirService: TurnirService,
    private klubService: KlubService,
    private toast: ToastService
  ) {}

  ngOnInit(): void {
    this.ucitajZahteve();
    this.ucitajTurnire();
    this.ucitajKlubove();
  }

  postaviTab(tab: Tab): void {
    this.aktivniTab = tab;
  }

  ucitajZahteve(): void {
    this.ucitavanjeZahteva = true;
    this.greskaZahteva = '';
    this.turnirService.getZahtevi().subscribe({
      next: zahtevi => { this.zahtevi = zahtevi; this.ucitavanjeZahteva = false; },
      error: () => { this.greskaZahteva = 'Greška pri učitavanju zahteva.'; this.ucitavanjeZahteva = false; }
    });
  }

  get nacekanju(): Turnir[] {
    return this.zahtevi.filter(z => z.status === StatusTurnira.NaCekanju);
  }

  get odbijeni(): Turnir[] {
    return this.zahtevi.filter(z => z.status === StatusTurnira.Odbijen);
  }

  zapocniPotvrdu(id: number, akcija: 'odobri' | 'odbij'): void {
    this.potvrdaAkcije = { id, akcija };
  }

  otkaziPotvrdu(): void {
    this.potvrdaAkcije = null;
  }

  izvrsiAkciju(): void {
    if (!this.potvrdaAkcije) return;
    const { id, akcija } = this.potvrdaAkcije;
    this.akcijaUToku = true;

    const poziv = akcija === 'odobri'
      ? this.turnirService.odobriTurnir(id)
      : this.turnirService.odbijTurnir(id);

    poziv.subscribe({
      next: () => {
        this.akcijaUToku = false;
        this.potvrdaAkcije = null;
        this.toast.show(akcija === 'odobri' ? 'Turnir je odobren.' : 'Turnir je odbijen.', 'success');
        this.ucitajZahteve();
        this.mapaZrebova = {};
        this.turnirService.ucitajSveTurnire();
      },
      error: () => {
        this.akcijaUToku = false;
        this.potvrdaAkcije = null;
        this.toast.show('Greška pri izvršavanju akcije.', 'error');
      }
    });
  }

  ucitajTurnire(): void {
    this.ucitavanjeTurnira = true;
    this.greskaTurnira = '';
    this.turnirService.ucitajSveTurnire();
    this.turnirService.uzmiSveTurnire().subscribe({
      next: turniri => {
        this.aktivniTurniri = turniri.filter(
          t => t.status === StatusTurnira.Aktivan || t.status === StatusTurnira.UToku
        );
        this.ucitavanjeTurnira = false;
        this.ucitajStatuseZrebova();
      },
      error: () => { this.greskaTurnira = 'Greška pri učitavanju turnira.'; this.ucitavanjeTurnira = false; }
    });
  }

  ucitajStatuseZrebova(): void {
    const neprovereni = this.aktivniTurniri.filter(t => !(t.id in this.mapaZrebova));
    if (neprovereni.length === 0) return;
    this.ucitavanjeStatusaZreba = true;
    let ceka = neprovereni.length;
    const gotovo = () => { if (--ceka === 0) this.ucitavanjeStatusaZreba = false; };

    neprovereni.forEach(t => {
      this.turnirService.uzmiZreb(t.id).subscribe({
        next: podaci => { this.mapaZrebova[t.id] = podaci?.napravljeno ?? null; gotovo(); },
        error: () => { this.mapaZrebova[t.id] = null; gotovo(); }
      });
    });
  }

  imaZreb(id: number): boolean {
    return this.mapaZrebova[id] != null;
  }

  datumZreba(id: number): string | null {
    return this.mapaZrebova[id] ?? null;
  }

  prijaveSuZavrsene(t: Turnir): boolean {
    return new Date(t.datumZavrsetkaPrijave as string) < new Date();
  }

  mozeGenerisati(t: Turnir): boolean {
    return !this.ucitavanjeStatusaZreba && !this.imaZreb(t.id) && this.prijaveSuZavrsene(t);
  }

  zapocniZrebAkciju(turnir: Turnir, akcija: 'generisi' | 'obrisi'): void {
    this.potvrdaZreba = { id: turnir.id, naziv: turnir.naziv, akcija };
  }

  otkaziZrebAkciju(): void {
    this.potvrdaZreba = null;
  }

  izvrsiZrebAkciju(): void {
    if (!this.potvrdaZreba) return;
    const { id, akcija } = this.potvrdaZreba;
    this.zrebAkcijaUToku = true;

    const poziv = akcija === 'generisi'
      ? this.turnirService.generisiZreb(id)
      : this.turnirService.obrisiZreb(id);

    poziv.subscribe({
      next: (podaci) => {
        this.zrebAkcijaUToku = false;
        this.potvrdaZreba = null;
        if (akcija === 'generisi') {
          this.mapaZrebova[id] = podaci?.napravljeno ?? new Date().toISOString();
          this.toast.show('Izvlačenje je uspešno generisano.', 'success');
        } else {
          this.mapaZrebova[id] = null;
          this.toast.show('Izvlačenje je obrisano.', 'success');
        }
      },
      error: (err) => {
        this.zrebAkcijaUToku = false;
        this.potvrdaZreba = null;
        const poruka = err?.error ?? (akcija === 'generisi' ? 'Greška pri generisanju izvlačenja.' : 'Greška pri brisanju izvlačenja.');
        this.toast.show(poruka, 'error');
      }
    });
  }

  mozePokrenutiTurnir(t: Turnir): boolean {
    return t.status === StatusTurnira.Aktivan &&
      this.imaZreb(t.id) &&
      this.prijaveSuZavrsene(t) &&
      !this.ucitavanjeStatusaZreba;
  }

  zapocniPokreni(t: Turnir): void {
    this.potvrdaPokreni = { id: t.id, naziv: t.naziv };
  }

  otkaziPokreni(): void {
    this.potvrdaPokreni = null;
  }

  izvrsiPokreni(): void {
    if (!this.potvrdaPokreni) return;
    const { id } = this.potvrdaPokreni;
    this.pokreniAkcijaUToku = true;

    this.turnirService.postaviStatusTurnira(id, StatusTurnira.UToku).subscribe({
      next: () => {
        this.pokreniAkcijaUToku = false;
        this.potvrdaPokreni = null;
        this.toast.show('Turnir je pokrenut.', 'success');
        this.mapaZrebova = {};
        this.turnirService.ucitajSveTurnire();
        this.ucitajTurnire();
      },
      error: () => {
        this.pokreniAkcijaUToku = false;
        this.potvrdaPokreni = null;
        this.toast.show('Greška pri pokretanju turnira.', 'error');
      }
    });
  }

  ucitajKlubove(): void {
    this.ucitavanjeKlubova = true;
    this.greskaKlubova = '';
    this.klubService.ucitajSveKlubove();
    this.klubService.uzmiSveKlubove().subscribe({
      next: klubovi => { this.klubovi = klubovi; this.ucitavanjeKlubova = false; },
      error: () => { this.greskaKlubova = 'Greška pri učitavanju klubova.'; this.ucitavanjeKlubova = false; }
    });
  }

  zapocniBrisanjeKluba(klub: Klub): void {
    this.potvrdaBrisanjaKluba = { id: klub.id, naziv: klub.naziv };
  }

  otkaziBrisanjeKluba(): void {
    this.potvrdaBrisanjaKluba = null;
  }

  izvrsiObrisiKluba(): void {
    if (!this.potvrdaBrisanjaKluba) return;
    const { id } = this.potvrdaBrisanjaKluba;
    this.brisanjeKlubaUToku = true;

    this.klubService.obrisiKlub(id).subscribe({
      next: () => {
        this.brisanjeKlubaUToku = false;
        this.potvrdaBrisanjaKluba = null;
        this.toast.show('Klub je obrisan.', 'info');
        this.ucitajKlubove();
      },
      error: () => {
        this.brisanjeKlubaUToku = false;
        this.potvrdaBrisanjaKluba = null;
        this.toast.show('Greška pri brisanju kluba.', 'error');
      }
    });
  }
}
