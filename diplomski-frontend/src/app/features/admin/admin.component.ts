import { Component, OnInit, DestroyRef, inject, computed, signal, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router, ActivatedRoute } from '@angular/router';
import { Dialog } from '@angular/cdk/dialog';
import { TurnirService } from '../../core/services/turnir.service';
import { KlubService } from '../../core/services/klub.service';
import { ToastService } from '../../core/services/toast.service';
import { LoadingComponent } from '../../shared/components/loading/loading.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { Turnir, StatusTurnira, TipTakmicenja } from '../../core/models/turnir.model';
import { prikazKotizacije } from '../../core/utils/kotizacija';
import { Klub } from '../../core/models/klub.model';
import { SezoneAdminComponent } from './sezone/sezone-admin.component';
import { GreskaService } from '../../core/services/greska.service';
import { DatePipe, NgTemplateOutlet } from '@angular/common';
import { prikazStatusaTurnira } from '../../core/utils/status-turnira';
import { filtrirajKlubove } from '../../core/utils/pretraga-klubova';
import { PotvrdaDialogComponent, PotvrdaDialogPodaci } from '../../shared/components/potvrda-dialog/potvrda-dialog.component';

type Tab = 'zahtevi' | 'turniri' | 'klubovi' | 'sezone';

/** Vraća novi skup sa dodatim ili uklonjenim id-jem (nova referenca zbog OnPush). */
function prebaciUSkupu(skup: Set<number>, id: number): Set<number> {
  const novi = new Set(skup);
  if (!novi.delete(id)) novi.add(id);
  return novi;
}

@Component({
  selector: 'app-admin',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [LoadingComponent, AlertComponent, SezoneAdminComponent, DatePipe, NgTemplateOutlet],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.css'
})
export class AdminComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  private turnirService = inject(TurnirService);
  private klubService = inject(KlubService);
  private toast = inject(ToastService);
  private greska = inject(GreskaService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private dialog = inject(Dialog);

  aktivniTab: Tab = 'zahtevi';
  StatusTurnira = StatusTurnira;
  /** Status za badge (Turnir završen / U toku / Prijave od … / Prijave aktivne / Prijave zatvorene). */
  readonly prikazStatusa = prikazStatusaTurnira;
  readonly prikazKotizacije = prikazKotizacije;

  /** Zahtevi (id) čija je kartica proširena dugmetom Informacije. */
  prosireniZahtevi = new Set<number>();
  /** Klubovi (id) čija je kartica proširena dugmetom Informacije. */
  prosireniKlubovi = new Set<number>();

  prebaciInformacije(id: number): void {
    this.prosireniZahtevi = prebaciUSkupu(this.prosireniZahtevi, id);
  }

  jeProsiren(id: number): boolean {
    return this.prosireniZahtevi.has(id);
  }

  prebaciInformacijeKluba(id: number): void {
    this.prosireniKlubovi = prebaciUSkupu(this.prosireniKlubovi, id);
  }

  jeKlubProsiren(id: number): boolean {
    return this.prosireniKlubovi.has(id);
  }

  /** Svi turniri koje je klub prijavio (odobreni + zahtevi), najnoviji datum prvi. */
  turniriKluba(klubId: number): Turnir[] {
    const poId = new Map<number, Turnir>();
    for (const t of [...this.turnirService.turniri(), ...this.zahtevi]) {
      if (t.podnosilacKlubId === klubId) poId.set(t.id, t);
    }
    return [...poId.values()].sort(
      (a, b) => new Date(b.datumOdrzavanja).getTime() - new Date(a.datumOdrzavanja).getTime()
    );
  }

  oznakaTipaTakmicenja(tip: TipTakmicenja | null | undefined): string {
    switch (tip) {
      case TipTakmicenja.Prvenstvo: return 'Prvenstvo';
      case TipTakmicenja.Kup: return 'Kup';
      case TipTakmicenja.Pozivni: return 'Pozivni turnir';
      default: return '—';
    }
  }

  oznakaTrajanja(dani: number | null | undefined): string {
    const n = dani ?? 1;
    const m10 = n % 10, m100 = n % 100;
    return `${n} ${m10 === 1 && m100 !== 11 ? 'dan' : 'dana'}`;
  }

  zahtevi: Turnir[] = [];
  ucitavanjeZahteva = false;
  greskaZahteva = '';
  akcijaUToku = false;

  /** Aktivni i turniri u toku, sortirani po datumu održavanja: najdalji u budućnosti prvi. */
  readonly aktivniTurniri = computed(() =>
    this.turnirService.turniri()
      .filter(t => t.status === StatusTurnira.Aktivan || t.status === StatusTurnira.UToku)
      .sort((a, b) => new Date(b.datumOdrzavanja).getTime() - new Date(a.datumOdrzavanja).getTime())
  );
  readonly ucitavanjeTurnira = computed(() => this.turnirService.ucitavanje());
  greskaTurnira = '';
  zrebAkcijaUToku = false;

  mapaZrebova: Record<number, string | null> = {};
  ucitavanjeStatusaZreba = false;

  pokreniAkcijaUToku = false;

  readonly klubovi = computed(() => this.klubService.klubovi());
  readonly pretragaKlubova = signal('');
  readonly filtriraniKlubovi = computed(() => filtrirajKlubove(this.klubovi(), this.pretragaKlubova()));
  readonly ucitavanjeKlubova = computed(() => this.klubService.ucitavanje());
  greskaKlubova = '';
  brisanjeKlubaUToku = false;

  ngOnInit(): void {
    this.route.queryParamMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(p => {
      const tab = p.get('tab') as Tab | null;
      if (tab && ['zahtevi', 'turniri', 'klubovi', 'sezone'].includes(tab)) {
        this.aktivniTab = tab;
      }
    });
    this.ucitajZahteve();
    this.turnirService.ucitajSveTurnire();
    this.klubService.ucitajSveKlubove();
  }

  postaviTab(tab: Tab): void {
    this.router.navigate([], { queryParams: { tab }, queryParamsHandling: 'merge' });
  }

  ucitajZahteve(): void {
    this.ucitavanjeZahteva = true;
    this.greskaZahteva = '';
    this.turnirService.getZahtevi().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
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
    const ref = this.dialog.open<boolean>(PotvrdaDialogComponent, {
      data: {
        poruka: akcija === 'odobri' ? 'Odobriti ovaj turnir?' : 'Odbiti ovaj turnir?',
        potvrdiTekst: akcija === 'odobri' ? 'Odobri' : 'Odbij',
        opasnost: akcija === 'odbij',
      } satisfies PotvrdaDialogPodaci,
    });
    ref.closed.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(r => {
      if (r) this.izvrsiAkcijuZa(id, akcija);
    });
  }

  private izvrsiAkcijuZa(id: number, akcija: 'odobri' | 'odbij'): void {
    this.akcijaUToku = true;
    const poziv = akcija === 'odobri' ? this.turnirService.odobriTurnir(id) : this.turnirService.odbijTurnir(id);
    poziv.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.akcijaUToku = false;
        this.toast.show(akcija === 'odobri' ? 'Turnir je odobren.' : 'Turnir je odbijen.', 'success');
        this.ucitajZahteve();
        this.mapaZrebova = {};
        this.turnirService.ucitajSveTurnire();
      },
      error: () => { this.akcijaUToku = false; this.toast.show('Greška pri izvršavanju akcije.', 'error'); }
    });
  }

  ucitajStatuseZrebova(): void {
    const neprovereni = this.aktivniTurniri().filter(t => !(t.id in this.mapaZrebova));
    if (neprovereni.length === 0) return;
    this.ucitavanjeStatusaZreba = true;
    let ceka = neprovereni.length;
    const gotovo = () => { if (--ceka === 0) this.ucitavanjeStatusaZreba = false; };

    neprovereni.forEach(t => {
      this.turnirService.uzmiZreb(t.id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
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
    const ref = this.dialog.open<boolean>(PotvrdaDialogComponent, {
      data: {
        naslov: turnir.naziv,
        poruka: akcija === 'generisi'
          ? 'Generisati izvlačenje za ovaj turnir? Postojeće biće zamenjeno.'
          : 'Obrisati izvlačenje za ovaj turnir? Ova akcija je nepovratna.',
        potvrdiTekst: akcija === 'generisi' ? 'Generiši' : 'Obriši',
        opasnost: true,
      } satisfies PotvrdaDialogPodaci,
    });
    ref.closed.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(r => {
      if (r) this.izvrsiZrebAkcijuZa(turnir.id, akcija);
    });
  }

  private izvrsiZrebAkcijuZa(id: number, akcija: 'generisi' | 'obrisi'): void {
    this.zrebAkcijaUToku = true;
    const poziv = akcija === 'generisi' ? this.turnirService.generisiZreb(id) : this.turnirService.obrisiZreb(id);
    poziv.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (podaci) => {
        this.zrebAkcijaUToku = false;
        if (akcija === 'generisi') {
          const p = podaci as { napravljeno?: string } | null;
          this.mapaZrebova[id] = p?.napravljeno ?? new Date().toISOString();
          this.toast.show('Izvlačenje je uspešno generisano.', 'success');
        } else {
          this.mapaZrebova[id] = null;
          this.toast.show('Izvlačenje je obrisano.', 'success');
        }
        this.cdr.markForCheck();
      },
      error: (err) => {
        this.zrebAkcijaUToku = false;
        this.toast.show(this.greska.izvuciPoruku(err, akcija === 'generisi' ? 'Greška pri generisanju izvlačenja.' : 'Greška pri brisanju izvlačenja.'), 'error');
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
    const ref = this.dialog.open<boolean>(PotvrdaDialogComponent, {
      data: {
        naslov: t.naziv,
        poruka: 'Pokrenuti turnir? Status će biti promenjen u "U toku".',
        potvrdiTekst: 'Pokreni',
        opasnost: false,
      } satisfies PotvrdaDialogPodaci,
    });
    ref.closed.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(r => {
      if (r) this.izvrsiPokreniZa(t.id);
    });
  }

  private izvrsiPokreniZa(id: number): void {
    this.pokreniAkcijaUToku = true;
    this.turnirService.postaviStatusTurnira(id, StatusTurnira.UToku).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.pokreniAkcijaUToku = false;
        this.toast.show('Turnir je pokrenut.', 'success');
        this.mapaZrebova = {};
        this.turnirService.ucitajSveTurnire();
        this.ucitajStatuseZrebova();
      },
      error: () => { this.pokreniAkcijaUToku = false; this.toast.show('Greška pri pokretanju turnira.', 'error'); }
    });
  }

  zapocniBrisanjeKluba(klub: Klub): void {
    const ref = this.dialog.open<boolean>(PotvrdaDialogComponent, {
      data: {
        naslov: klub.naziv,
        poruka: 'Obrisati ovaj klub? Ova akcija je nepovratna i briše sve takmičare kluba.',
        potvrdiTekst: 'Obriši',
        opasnost: true,
      } satisfies PotvrdaDialogPodaci,
    });
    ref.closed.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(r => {
      if (r) this.izvrsiObrisiKlubaZa(klub.id);
    });
  }

  private izvrsiObrisiKlubaZa(id: number): void {
    this.brisanjeKlubaUToku = true;
    this.klubService.obrisiKlub(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.brisanjeKlubaUToku = false;
        this.toast.show('Klub je obrisan.', 'info');
        this.klubService.ucitajSveKlubove();
      },
      error: () => { this.brisanjeKlubaUToku = false; this.toast.show('Greška pri brisanju kluba.', 'error'); }
    });
  }
}
