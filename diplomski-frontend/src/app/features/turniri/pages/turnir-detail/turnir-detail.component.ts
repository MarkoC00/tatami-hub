import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';
import { BracketComponent } from '../../components/bracket/bracket.component';
import { TurnirService } from '../../../../core/services/turnir.service';
import { TakmicarService } from '../../../../core/services/takmicar.service';
import { AuthService } from '../../../../core/services/auth.service';
import { ToastService } from '../../../../core/services/toast.service';
import { Turnir, StatusTurnira, TipPrijave } from '../../../../core/models/turnir.model';
import { RezultatiZreba, ZrebKategorija } from '../../../../core/models/mec-zrebanja.model';
import { Takmicar } from '../../../../core/models/takmicar.model';

@Component({
  selector: 'app-turnir-detail',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    CardComponent,
    LoadingComponent,
    AlertComponent,
    BracketComponent
  ],
  templateUrl: './turnir-detail.component.html',
  styleUrl: './turnir-detail.component.css'
})
export class TurnirDetailComponent implements OnInit {
  turnir: Turnir | null = null;
  zreb: RezultatiZreba | null = null;
  izabranaKategorijaId: number | null = null;
  ucitava = false;
  ucitavanjeZreba = false;
  greska = false;
  prikaziZreb = false;
  greskaZreba = '';
  StatusTurnira = StatusTurnira;

  ucesnici: any = null;

  mojeTakmicari: Takmicar[] = [];
  prijave: any[] = [];
  izabranTakmicarId: number | null = null;
  izabraneKategorije: TipPrijave[] = [];
  prijavljivanje = false;
  greskaPrijave = '';

  sveKategorije = [
    { vrednost: TipPrijave.PojedinacneKate, oznaka: 'Pojedinačne Kate' },
    { vrednost: TipPrijave.PojedinacneBorbe, oznaka: 'Pojedinačne Borbe' },
    { vrednost: TipPrijave.EkipnoKate, oznaka: 'Ekipno Kate' },
    { vrednost: TipPrijave.EkipnoBorbe, oznaka: 'Ekipno Borbe' }
  ];

  constructor(
    private route: ActivatedRoute,
    private turnirService: TurnirService,
    private takmicarService: TakmicarService,
    public auth: AuthService,
    private toast: ToastService
  ) { }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.ucitajTurnir(parseInt(params['id']));
      }
    });
  }

  ucitajTurnir(id: number): void {
    this.ucitava = true;
    this.turnirService.uzmiTurnirPoId(id).subscribe({
      next: (turnir) => {
        this.turnir = turnir;
        this.ucitava = false;
        this.ucitajPrijave(id);
        this.ucitajUcesnike(id);
        if (this.auth.isKlub() && turnir.status === StatusTurnira.Aktivan) {
          this.ucitajMojeTakmicara();
        }
      },
      error: () => {
        this.greska = true;
        this.ucitava = false;
      }
    });
  }

  ucitajMojeTakmicara(): void {
    const id = this.auth.klubId();
    if (!id) return;
    this.takmicarService.uzmiTakmicareZaKlub(id).subscribe({
      next: t => this.mojeTakmicari = t,
      error: () => this.toast.show('Greška pri učitavanju takmičara.', 'error')
    });
  }

  ucitajUcesnike(turnirId: number): void {
    this.turnirService.getUcesnici(turnirId).subscribe({
      next: podaci => this.ucesnici = podaci,
      error: () => {}
    });
  }

  ucitajPrijave(turnirId: number): void {
    this.turnirService.getPrijaveZaTurnir(turnirId).subscribe({
      next: p => this.prijave = p,
      error: () => this.toast.show('Greška pri učitavanju prijava.', 'error')
    });
  }

  priPromeniTakmicara(id: number): void {
    this.izabranTakmicarId = id;
    this.izabraneKategorije = [];
    this.greskaPrijave = '';
  }

  jeKategorijaPrijavljena(tipPrijave: TipPrijave): boolean {
    if (!this.izabranTakmicarId) return false;
    return this.prijave.some(p => p.takmicarId === this.izabranTakmicarId && p.tipPrijave === tipPrijave);
  }

  jeKategorijaIzabrana(tipPrijave: TipPrijave): boolean {
    return this.izabraneKategorije.includes(tipPrijave);
  }

  preklopiKategoriju(tipPrijave: TipPrijave): void {
    const idx = this.izabraneKategorije.indexOf(tipPrijave);
    if (idx >= 0) {
      this.izabraneKategorije.splice(idx, 1);
    } else {
      this.izabraneKategorije.push(tipPrijave);
    }
  }

  takmicarPotpunoPrijavljen(id: number): boolean {
    const prijavljeniTipovi = this.prijave
      .filter(p => p.takmicarId === id)
      .map(p => p.tipPrijave as string);
    return this.sveKategorije.every(k => prijavljeniTipovi.includes(k.vrednost));
  }

  prijaviSe(): void {
    if (!this.turnir || !this.izabranTakmicarId || this.izabraneKategorije.length === 0) return;
    this.prijavljivanje = true;
    this.greskaPrijave = '';
    this.turnirService.prijaviTakmicara(this.turnir.id, this.izabranTakmicarId, this.izabraneKategorije).subscribe({
      next: () => {
        this.prijavljivanje = false;
        this.izabranTakmicarId = null;
        this.izabraneKategorije = [];
        this.toast.show('Takmičar je uspešno prijavljen!', 'success');
        this.ucitajPrijave(this.turnir!.id);
      },
      error: (err) => {
        this.prijavljivanje = false;
        this.greskaPrijave = err?.error ?? 'Greška pri prijavi.';
      }
    });
  }

  oznakaTipaPrijave(tip: string): string {
    const mapa: Record<string, string> = {
      PojedinacneKate: 'Ind. Kate',
      PojedinacneBorbe: 'Ind. Borbe',
      EkipnoKate: 'Ekip. Kate',
      EkipnoBorbe: 'Ekip. Borbe'
    };
    return mapa[tip] ?? tip;
  }

  ucitajZreb(): void {
    if (!this.turnir) return;
    this.ucitavanjeZreba = true;
    this.greskaZreba = '';
    this.prikaziZreb = false;
    this.turnirService.uzmiZreb(this.turnir.id).subscribe({
      next: (podaci) => {
        this.zreb = podaci;
        this.prikaziZreb = true;
        this.ucitavanjeZreba = false;
        this.izabranaKategorijaId = podaci.kategorije[0]?.id ?? null;
      },
      error: (err) => {
        this.ucitavanjeZreba = false;
        if (err.status === 404) {
          this.greskaZreba = 'Izvlačenje još nije napravljeno za ovaj turnir.';
        } else {
          this.toast.show('Greška pri učitavanju izvlačenja.', 'error');
        }
      }
    });
  }

  odaberiKategoriju(id: number): void {
    this.izabranaKategorijaId = id;
  }

  get izabranaKategorija(): ZrebKategorija | null {
    return this.zreb?.kategorije.find(k => k.id === this.izabranaKategorijaId) ?? null;
  }

  jeBorbenaKategorija(kat: ZrebKategorija): boolean {
    return kat.mecevi !== null && kat.mecevi !== undefined;
  }

  onPobednikIzabran(event: { mecId: number; pobednikId: number }, kategorijaId: number): void {
    this.turnirService.postavljPobednika(event.mecId, event.pobednikId).subscribe({
      next: (azuriraniMecevi) => {
        if (!this.zreb) return;
        const kat = this.zreb.kategorije.find(k => k.id === kategorijaId);
        if (kat) kat.mecevi = azuriraniMecevi;
        this.toast.show('Pobednik je postavljen.', 'success');
      },
      error: (err) => this.toast.show(err?.error ?? 'Greška pri postavljanju pobednika.', 'error')
    });
  }

  daniDoTurnira(): number {
    if (!this.turnir) return 0;
    const now = new Date();
    const datumTurnira = new Date(this.turnir.datumOdrzavanja);
    const diff = datumTurnira.getTime() - now.getTime();
    return Math.ceil(diff / (1000 * 3600 * 24));
  }
}
