import {
  Component, OnInit, input, inject, ChangeDetectionStrategy, ChangeDetectorRef, DestroyRef
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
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
    this.ucitavanjeEligibilnih = true;
    this.turnirService.uzmiEligibilneKategorije(this.turnir().id, id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: lista => { this.eligibilneKategorije = lista; this.ucitavanjeEligibilnih = false; this.cdr.markForCheck(); },
        error: () => { this.ucitavanjeEligibilnih = false; }
      });
  }

  filtriraniTakmicari(): Takmicar[] {
    const q = this.pretragaTakmicara.trim().toLowerCase();
    if (!q) return this.mojeTakmicari.slice(0, 10);
    return this.mojeTakmicari.filter(t =>
      (t.ime + ' ' + t.prezime).toLowerCase().includes(q) || t.prezime.toLowerCase().includes(q)
    ).slice(0, 20);
  }

  imeIzabranog(): string {
    const t = this.mojeTakmicari.find(x => x.id === this.izabranTakmicarId);
    return t ? `${t.ime} ${t.prezime}` : '';
  }

  otkaziIzbor(): void {
    this.izabranTakmicarId = null;
    this.eligibilneKategorije = [];
    this.izabraneKategorije = [];
  }

  jeEligibilna(tip: TipPrijave): boolean {
    return this.eligibilneKategorije.includes(tip);
  }

  jeKategorijaPrijavljena(tipPrijave: TipPrijave): boolean {
    if (!this.izabranTakmicarId) return false;
    return (this.prijave as { takmicarId: number; tipPrijave: TipPrijave }[])
      .some(p => p.takmicarId === this.izabranTakmicarId && p.tipPrijave === tipPrijave);
  }

  jeKategorijaIzabrana(tipPrijave: TipPrijave): boolean {
    return this.izabraneKategorije.includes(tipPrijave);
  }

  preklopiKategoriju(tipPrijave: TipPrijave): void {
    const idx = this.izabraneKategorije.indexOf(tipPrijave);
    if (idx >= 0) this.izabraneKategorije.splice(idx, 1);
    else this.izabraneKategorije.push(tipPrijave);
  }

  takmicarPotpunoPrijavljen(id: number): boolean {
    const tipovi = (this.prijave as { takmicarId: number; tipPrijave: string }[])
      .filter(p => p.takmicarId === id).map(p => p.tipPrijave);
    return this.sveKategorije.every(k => tipovi.includes(k.vrednost));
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

  prijaviSe(): void {
    if (!this.izabranTakmicarId || this.izabraneKategorije.length === 0) return;
    this.prijavljivanje = true;
    this.greskaPrijave = '';
    this.turnirService.prijaviTakmicara(this.turnir().id, this.izabranTakmicarId, this.izabraneKategorije)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.prijavljivanje = false;
          this.izabranTakmicarId = null;
          this.izabraneKategorije = [];
          this.toast.show('Takmičar je uspešno prijavljen!', 'success');
          this.ucitajPrijave();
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
