import {
  Component, OnInit, OnChanges, ElementRef, ViewChild, input, inject,
  ChangeDetectionStrategy, ChangeDetectorRef, DestroyRef
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Turnir, StatusTurnira } from '../../../../../../core/models/turnir.model';
import { RezultatiZreba, ZrebKategorija, MecTakmicar } from '../../../../../../core/models/mec-zrebanja.model';
import { TurnirService } from '../../../../../../core/services/turnir.service';
import { AuthService } from '../../../../../../core/services/auth.service';
import { ToastService } from '../../../../../../core/services/toast.service';
import { StampanjeService, StampanjeMeta } from '../../../../../../core/services/stampanje.service';
import { BracketComponent } from '../../../../components/bracket/bracket.component';
import { LoadingComponent } from '../../../../../../shared/components/loading/loading.component';

@Component({
  selector: 'app-zreb-prikaz',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BracketComponent, LoadingComponent],
  templateUrl: './zreb-prikaz.component.html',
  styleUrl: './zreb-prikaz.component.css',
})
export class ZrebPrikazComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  private turnirService = inject(TurnirService);
  public auth = inject(AuthService);
  private toast = inject(ToastService);
  private stampanjeService = inject(StampanjeService);

  @ViewChild('bracketZona') bracketZona?: ElementRef<HTMLElement>;

  turnir = input.required<Turnir>();

  zreb: RezultatiZreba | null = null;
  ucitavanjeZreba = false;
  prikaziZreb = false;
  greskaZreba = '';
  izabranaKategorijaId: number | null = null;
  izabraniTip: 'borbe' | 'kate' = 'borbe';
  izabranaUzrasnaGrupa: string | null = null;

  StatusTurnira = StatusTurnira;

  ngOnInit(): void {
    this.ucitajZreb();
  }

  ucitajZreb(): void {
    this.ucitavanjeZreba = true;
    this.greskaZreba = '';
    this.prikaziZreb = false;
    this.turnirService.uzmiZreb(this.turnir().id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: podaci => {
          this.ucitavanjeZreba = false;
          if (!podaci) {
            // Nema izvlačenja: ništa se ne prikazuje (osveži prikaz da se ugasi učitavanje)
            this.cdr.markForCheck();
            return;
          }
          this.zreb = podaci;
          this.prikaziZreb = true;
          const prva = podaci.kategorije[0];
          this.izabraniTip = prva && this.jeBorbena(prva) ? 'borbe' : 'kate';
          this.izabranaUzrasnaGrupa = prva ? this.uzrasnaIzNaziva(prva.naziv) : null;
          this.izabranaKategorijaId = prva?.id ?? null;
          this.cdr.markForCheck();
        },
        error: err => {
          this.ucitavanjeZreba = false;
          if (err.status !== 404) this.toast.show('Greška pri učitavanju izvlačenja.', 'error');
          this.cdr.markForCheck();
        }
      });
  }

  odaberiKategoriju(id: number): void { this.izabranaKategorijaId = id; }

  get izabranaKategorija(): ZrebKategorija | null {
    return this.zreb?.kategorije.find(k => k.id === this.izabranaKategorijaId) ?? null;
  }

  jeBorbena(kat: ZrebKategorija): boolean {
    const tip = kat.naziv.split('•')[0].trim().toLowerCase();
    return tip === 'borbe' || tip === 'ekipno borbe';
  }

  private uzrasnaIzNaziva(naziv: string): string {
    return naziv.split('•')[1]?.trim() ?? '';
  }

  kratakNaziv(naziv: string): string {
    const deo = naziv.split('•').slice(2).join('•').trim();
    return deo || naziv;
  }

  get dostupniTipovi(): ('borbe' | 'kate')[] {
    if (!this.zreb) return [];
    const tipovi: ('borbe' | 'kate')[] = [];
    if (this.zreb.kategorije.some(k => this.jeBorbena(k))) tipovi.push('borbe');
    if (this.zreb.kategorije.some(k => !this.jeBorbena(k))) tipovi.push('kate');
    return tipovi;
  }

  get dostupneUzrasneGrupe(): string[] {
    if (!this.zreb) return [];
    const filtered = this.zreb.kategorije.filter(k =>
      this.izabraniTip === 'borbe' ? this.jeBorbena(k) : !this.jeBorbena(k)
    );
    return [...new Set(filtered.map(k => this.uzrasnaIzNaziva(k.naziv)))];
  }

  get filtriranjeKategorije(): ZrebKategorija[] {
    if (!this.zreb) return [];
    return this.zreb.kategorije.filter(k => {
      const tipOk = this.izabraniTip === 'borbe' ? this.jeBorbena(k) : !this.jeBorbena(k);
      const grupaOk = !this.izabranaUzrasnaGrupa || this.uzrasnaIzNaziva(k.naziv) === this.izabranaUzrasnaGrupa;
      return tipOk && grupaOk;
    });
  }

  odaberiTip(tip: 'borbe' | 'kate'): void {
    this.izabraniTip = tip;
    const prvaUGrupi = this.zreb!.kategorije.find(k =>
      tip === 'borbe' ? this.jeBorbena(k) : !this.jeBorbena(k)
    );
    this.izabranaUzrasnaGrupa = prvaUGrupi ? this.uzrasnaIzNaziva(prvaUGrupi.naziv) : null;
    this.izabranaKategorijaId = prvaUGrupi?.id ?? null;
  }

  odaberiUzrasnuGrupu(grupa: string): void {
    this.izabranaUzrasnaGrupa = grupa;
    this.izabranaKategorijaId = this.filtriranjeKategorije[0]?.id ?? null;
  }

  onPobednikIzabran(event: { mecId: number; pobednikId: number }, kategorijaId: number): void {
    this.turnirService.postavljPobednika(event.mecId, event.pobednikId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: azuriraniMecevi => {
          if (!this.zreb) return;
          const kat = this.zreb.kategorije.find(k => k.id === kategorijaId);
          if (kat) kat.mecevi = azuriraniMecevi;
          this.toast.show('Pobednik je postavljen.', 'success');
          this.cdr.markForCheck();
        },
        error: err => this.toast.show(err?.error ?? 'Greška pri postavljanju pobednika.', 'error')
      });
  }

  sviFinaliImaoPobednika(): boolean {
    if (!this.zreb || this.zreb.kategorije.length === 0) return false;
    return this.zreb.kategorije.every(kat => {
      if (!kat.mecevi) return false;
      const dveNoge = kat.mecevi.some(m => m.noga === 2);
      if (dveNoge) {
        const finale = kat.mecevi.find(m => m.jeFinale);
        return finale != null && finale.pobednik != null;
      }
      const maxRunda = Math.max(...kat.mecevi.filter(m => !m.jeTreceMesto && !m.jeFinale).map(m => m.runda));
      const finale = kat.mecevi.find(m => !m.jeTreceMesto && !m.jeFinale && m.runda === maxRunda);
      return finale != null && finale.pobednik != null;
    });
  }

  zavrsiTurnir(): void {
    this.turnirService.postaviStatusTurnira(this.turnir().id, StatusTurnira.Zavrsen)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => { this.toast.show('Turnir je završen i rezultati su sačuvani.', 'success'); this.ucitajZreb(); },
        error: () => this.toast.show('Greška pri završavanju turnira.', 'error')
      });
  }

  mozeDaStampa(): boolean {
    const kat = this.izabranaKategorija;
    return !!(kat && kat.mecevi && kat.mecevi.length > 0);
  }

  get rezultatiKategorija(): { naziv: string; prvo: MecTakmicar | null; drugo: MecTakmicar | null; trece: MecTakmicar | null }[] {
    if (!this.zreb) return [];
    return this.zreb.kategorije.map(kat => {
      if (!kat.mecevi) return { naziv: kat.naziv, prvo: null, drugo: null, trece: null };
      const dveNoge = kat.mecevi.some(m => m.noga === 2);
      let finale = dveNoge
        ? kat.mecevi.find(m => m.jeFinale)
        : (() => {
            const maxR = Math.max(...kat.mecevi!.filter(m => !m.jeTreceMesto && !m.jeFinale).map(m => m.runda));
            return kat.mecevi!.find(m => !m.jeTreceMesto && !m.jeFinale && m.runda === maxR);
          })();
      const treceMec = kat.mecevi.find(m => m.jeTreceMesto);
      const prvo = finale?.pobednik ?? null;
      const drugoId = finale?.pobednik?.prijavaId === finale?.takmicar1?.prijavaId
        ? finale?.takmicar2 : finale?.takmicar1;
      const drugo = finale ? (drugoId ?? null) : null;
      const trece = treceMec?.pobednik ?? null;
      return { naziv: kat.naziv, prvo, drugo, trece };
    });
  }

  async stampajRaspored(): Promise<void> {
    if (!this.bracketZona || !this.izabranaKategorija) return;
    const kat = this.izabranaKategorija;
    const t = this.turnir();
    const meta: StampanjeMeta = {
      nazivTurnira: t.naziv,
      datum: new Date(t.datumOdrzavanja).toLocaleDateString('sr-RS'),
      lokacija: `${t.mestoOdrzavanja}, ${t.grad}`,
      tipKategorije: this.izabraniTip === 'borbe' ? 'Borbe' : 'Kate',
      nazivKategorije: kat.naziv,
      brojTakmicara: kat.prijave.length
    };
    await this.stampanjeService.stampaj(this.bracketZona.nativeElement, meta);
  }
}
