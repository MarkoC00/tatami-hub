import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';
import { BracketComponent } from '../../components/bracket/bracket.component';
import { CountdownComponent } from '../../../../shared/components/countdown/countdown.component';
import { EkipaFormComponent } from '../../components/ekipa-form/ekipa-form.component';
import { TurnirService } from '../../../../core/services/turnir.service';
import { TakmicarService } from '../../../../core/services/takmicar.service';
import { AuthService } from '../../../../core/services/auth.service';
import { ToastService } from '../../../../core/services/toast.service';
import { StampanjeService, StampanjeMeta } from '../../../../core/services/stampanje.service';
import { EkipaService } from '../../../../core/services/ekipa.service';
import { SezonaService } from '../../../../core/services/sezona.service';
import { Turnir, StatusTurnira, TipPrijave } from '../../../../core/models/turnir.model';
import { RezultatiZreba, ZrebKategorija, MecTakmicar } from '../../../../core/models/mec-zrebanja.model';
import { Takmicar } from '../../../../core/models/takmicar.model';
import { IEkipa, IEkipaKreiranje } from '../../../../core/models/ekipa.model';
import { IUzrasnaKategorija } from '../../../../core/models/sezona.model';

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
    BracketComponent,
    CountdownComponent,
    EkipaFormComponent
  ],
  templateUrl: './turnir-detail.component.html',
  styleUrl: './turnir-detail.component.css'
})
export class TurnirDetailComponent implements OnInit {
  turnir: Turnir | null = null;
  zreb: RezultatiZreba | null = null;
  izabranaKategorijaId: number | null = null;
  izabraniTip: 'borbe' | 'kate' = 'borbe';
  izabranaUzrasnaGrupa: string | null = null;
  ucitava = false;
  ucitavanjeZreba = false;
  greska = false;
  prikaziZreb = false;
  greskaZreba = '';
  StatusTurnira = StatusTurnira;

  @ViewChild('bracketZona') bracketZona?: ElementRef<HTMLElement>;

  ucesnici: any = null;

  mojeTakmicari: Takmicar[] = [];
  prijave: any[] = [];
  izabranTakmicarId: number | null = null;
  izabraneKategorije: TipPrijave[] = [];
  prijavljivanje = false;
  greskaPrijave = '';
  pretragaTakmicara = '';
  eligibilneKategorije: TipPrijave[] = [];
  ucitavanjeEligibilnih = false;

  ekipe: IEkipa[] = [];
  uzrasneKategorije: IUzrasnaKategorija[] = [];
  prikaziEkipaForm: 'kata' | 'kumite' | null = null;
  snimanjeEkipe = false;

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
    private toast: ToastService,
    private stampanjeService: StampanjeService,
    private ekipaService: EkipaService,
    private sezonaService: SezonaService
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
        this.ucitajZreb();
        this.ucitajEkipe(id);
        if (turnir.sezonaId) this.ucitajUzrasne(turnir.sezonaId);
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
    this.pretragaTakmicara = '';
    this.eligibilneKategorije = [];
    if (!this.turnir) return;
    this.ucitavanjeEligibilnih = true;
    this.turnirService.uzmiEligibilneKategorije(this.turnir.id, id).subscribe({
      next: lista => { this.eligibilneKategorije = lista; this.ucitavanjeEligibilnih = false; },
      error: () => { this.ucitavanjeEligibilnih = false; }
    });
  }

  filtriraniTakmicari(): Takmicar[] {
    const q = this.pretragaTakmicara.trim().toLowerCase();
    if (!q) return this.mojeTakmicari.slice(0, 10);
    return this.mojeTakmicari.filter(t =>
      (t.ime + ' ' + t.prezime).toLowerCase().includes(q) ||
      t.prezime.toLowerCase().includes(q)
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

  mojaPrijava(p: any): boolean {
    const klubId = this.auth.klubId();
    const takmicar = this.mojeTakmicari.find(t => t.id === p.takmicarId);
    return !!(takmicar && klubId && takmicar.klubId === klubId) || this.auth.jeAdmin();
  }

  obrisiPrijavu(prijavaId: number): void {
    if (!confirm('Ukloniti prijavu? Možeš se ponovo prijaviti za ispravan tip.')) return;
    this.turnirService.obrisiPrijavu(prijavaId).subscribe({
      next: () => {
        this.toast.show('Prijava uklonjena.', 'info');
        if (this.turnir) this.ucitajPrijave(this.turnir.id);
      },
      error: () => this.toast.show('Greška pri uklanjanju prijave.', 'error')
    });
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
        this.ucitavanjeZreba = false;
        if (!podaci) return;
        this.zreb = podaci;
        this.prikaziZreb = true;
        const prva = podaci.kategorije[0];
        this.izabraniTip = prva && this.jeBorbenaKategorija(prva) ? 'borbe' : 'kate';
        this.izabranaUzrasnaGrupa = prva ? this.uzrasnaGrupaIzNaziva(prva.naziv) : null;
        this.izabranaKategorijaId = prva?.id ?? null;
      },
      error: (err) => {
        this.ucitavanjeZreba = false;
        if (err.status !== 404) {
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
    const tip = kat.naziv.split('•')[0].trim().toLowerCase();
    return tip === 'borbe' || tip === 'ekipno borbe';
  }

  private uzrasnaGrupaIzNaziva(naziv: string): string {
    return naziv.split('•')[1]?.trim() ?? '';
  }

  kratakNaziv(naziv: string): string {
    const deo = naziv.split('•').slice(2).join('•').trim();
    return deo || naziv;
  }

  get dostupniTipovi(): ('borbe' | 'kate')[] {
    if (!this.zreb) return [];
    const tipovi: ('borbe' | 'kate')[] = [];
    if (this.zreb.kategorije.some(k => this.jeBorbenaKategorija(k))) tipovi.push('borbe');
    if (this.zreb.kategorije.some(k => !this.jeBorbenaKategorija(k))) tipovi.push('kate');
    return tipovi;
  }

  get dostupneUzrasneGrupe(): string[] {
    if (!this.zreb) return [];
    const filtered = this.zreb.kategorije.filter(k =>
      this.izabraniTip === 'borbe' ? this.jeBorbenaKategorija(k) : !this.jeBorbenaKategorija(k)
    );
    return [...new Set(filtered.map(k => this.uzrasnaGrupaIzNaziva(k.naziv)))];
  }

  get filtriranjeKategorije(): ZrebKategorija[] {
    if (!this.zreb) return [];
    return this.zreb.kategorije.filter(k => {
      const tipOk = this.izabraniTip === 'borbe' ? this.jeBorbenaKategorija(k) : !this.jeBorbenaKategorija(k);
      const grupaOk = !this.izabranaUzrasnaGrupa || this.uzrasnaGrupaIzNaziva(k.naziv) === this.izabranaUzrasnaGrupa;
      return tipOk && grupaOk;
    });
  }

  odaberiTip(tip: 'borbe' | 'kate'): void {
    this.izabraniTip = tip;
    const prvaUGrupi = this.zreb!.kategorije.find(k =>
      tip === 'borbe' ? this.jeBorbenaKategorija(k) : !this.jeBorbenaKategorija(k)
    );
    this.izabranaUzrasnaGrupa = prvaUGrupi ? this.uzrasnaGrupaIzNaziva(prvaUGrupi.naziv) : null;
    this.izabranaKategorijaId = prvaUGrupi?.id ?? null;
  }

  odaberiUzrasnuGrupu(grupa: string): void {
    this.izabranaUzrasnaGrupa = grupa;
    this.izabranaKategorijaId = this.filtriranjeKategorije[0]?.id ?? null;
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
    if (!this.turnir) return;
    this.turnirService.postaviStatusTurnira(this.turnir.id, StatusTurnira.Zavrsen).subscribe({
      next: () => {
        this.toast.show('Turnir je završen i rezultati su sačuvani.', 'success');
        this.ucitajTurnir(this.turnir!.id);
      },
      error: () => this.toast.show('Greška pri završavanju turnira.', 'error')
    });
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
        ? finale?.takmicar2
        : finale?.takmicar1;
      const drugo = finale ? (drugoId ?? null) : null;
      const trece = treceMec?.pobednik ?? null;
      return { naziv: kat.naziv, prvo, drugo, trece };
    });
  }

  daniDoTurnira(): number {
    if (!this.turnir) return 0;
    const now = new Date();
    const datumTurnira = new Date(this.turnir.datumOdrzavanja);
    const diff = datumTurnira.getTime() - now.getTime();
    return Math.ceil(diff / (1000 * 3600 * 24));
  }

  mozeDaStampa(): boolean {
    const kat = this.izabranaKategorija;
    return !!(kat && kat.mecevi && kat.mecevi.length > 0);
  }

  ucitajEkipe(turnirId: number): void {
    this.ekipaService.uzmiZaTurnir(turnirId).subscribe({
      next: e => this.ekipe = e,
      error: () => {}
    });
  }

  ucitajUzrasne(sezonaId: number): void {
    this.sezonaService.uzmiKonfiguraciju(sezonaId).subscribe({
      next: k => this.uzrasneKategorije = k.uzrasneKategorije,
      error: () => {}
    });
  }

  mojeEkipe(): IEkipa[] {
    const klubId = this.auth.klubId();
    if (this.auth.jeAdmin()) return this.ekipe;
    return this.ekipe.filter(e => e.klubId === klubId);
  }

  pokreniEkipaForm(tip: 'kata' | 'kumite'): void { this.prikaziEkipaForm = tip; }

  otkaziEkipaForm(): void { this.prikaziEkipaForm = null; }

  snimiEkipu(dto: IEkipaKreiranje): void {
    if (!this.turnir || !this.prikaziEkipaForm) return;
    const tip = this.prikaziEkipaForm;
    this.snimanjeEkipe = true;
    const obs = tip === 'kata'
      ? this.ekipaService.kreirajKata(this.turnir.id, dto)
      : this.ekipaService.kreirajKumite(this.turnir.id, dto);
    obs.subscribe({
      next: () => {
        this.snimanjeEkipe = false;
        this.prikaziEkipaForm = null;
        this.toast.show(`${tip === 'kata' ? 'Kata' : 'Kumite'} ekipa je registrovana.`, 'success');
        if (this.turnir) this.ucitajEkipe(this.turnir.id);
      },
      error: err => {
        this.snimanjeEkipe = false;
        this.toast.show(err?.error ?? 'Greška pri registraciji ekipe.', 'error');
      }
    });
  }

  obrisiEkipu(id: number): void {
    if (!confirm('Ukloniti ovu ekipu?')) return;
    this.ekipaService.obrisi(id).subscribe({
      next: () => {
        this.toast.show('Ekipa uklonjena.', 'info');
        if (this.turnir) this.ucitajEkipe(this.turnir.id);
      },
      error: () => this.toast.show('Greška pri brisanju ekipe.', 'error')
    });
  }

  async stampajRaspored(): Promise<void> {
    if (!this.bracketZona || !this.turnir || !this.izabranaKategorija) return;
    const kat = this.izabranaKategorija;
    const meta: StampanjeMeta = {
      nazivTurnira: this.turnir.naziv,
      datum: new Date(this.turnir.datumOdrzavanja).toLocaleDateString('sr-RS'),
      lokacija: `${this.turnir.mestoOdrzavanja}, ${this.turnir.grad}`,
      tipKategorije: this.izabraniTip === 'borbe' ? 'Borbe' : 'Kate',
      nazivKategorije: kat.naziv,
      brojTakmicara: kat.prijave.length
    };
    await this.stampanjeService.stampaj(this.bracketZona.nativeElement, meta);
  }
}
