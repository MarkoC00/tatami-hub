import { Component, OnInit, DestroyRef, inject, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { SrpskiValidatori } from '../../core/validators/validators';
import { balkanskiTelefon, porukaTelefona } from '../../core/validators/telefon.validator';
import { Router, RouterLink, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { KlubService } from '../../core/services/klub.service';
import { TakmicarService } from '../../core/services/takmicar.service';
import { TurnirService } from '../../core/services/turnir.service';
import { ToastService } from '../../core/services/toast.service';
import { Klub, IKlub } from '../../core/models/klub.model';
import { Takmicar, ITakmicar } from '../../core/models/takmicar.model';
import { Turnir, ITurnir, StatusTurnira } from '../../core/models/turnir.model';
import { LoadingComponent } from '../../shared/components/loading/loading.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { TakmicarFormComponent } from './components/takmicar-form/takmicar-form.component';
import { TurnirFormComponent } from './components/turnir-form/turnir-form.component';
import { OrganizovaniTurniriComponent } from './components/organizovani-turniri/organizovani-turniri.component';
import { prikazStatusaTurnira } from '../../core/utils/status-turnira';
import { filtrirajTakmicare } from '../../core/utils/pretraga-takmicara';

type Tab = 'klub' | 'takmicari' | 'turniri' | 'prijavljeni' | 'organizovani';

@Component({
  selector: 'app-moj-klub',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    LoadingComponent,
    AlertComponent,
    TakmicarFormComponent,
    TurnirFormComponent,
    OrganizovaniTurniriComponent
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './moj-klub.component.html',
  styleUrl: './moj-klub.component.css'
})
export class MojKlubComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  aktivniTab: Tab = 'klub';
  StatusTurnira = StatusTurnira;

  klub: Klub | null = null;
  ucitavanjeKluba = false;
  cuvanjeKluba = false;
  rezimUredivanjaKluba = false;
  klubForm!: FormGroup;
  greskaKluba = '';

  takmicari: Takmicar[] = [];
  pretragaTakmicara = '';

  get filtriraniTakmicari(): Takmicar[] {
    return filtrirajTakmicare(this.takmicari, this.pretragaTakmicara);
  }
  ucitavanjeTakmicara = false;
  prikaziFormTakmicara = false;
  takmicarZaUredjivanje?: Takmicar;
  cuvanjeTakmicara = false;
  greskaTakmicara = '';
  brisanjeTakmicaraId: number | null = null;

  turniri: Turnir[] = [];
  ucitavanjeTurnira = false;
  prikaziFormTurnira = false;
  turnirZaUredjivanje?: Turnir;
  cuvanjeTurnira = false;
  greskaTurnira = '';
  brisanjeTurniraId: number | null = null;

  prijavljeniTurniri: any[] = [];
  ucitavanjePrijavljenih = false;

  constructor(
    public auth: AuthService,
    private fb: FormBuilder,
    private klubService: KlubService,
    private takmicarService: TakmicarService,
    private turnirService: TurnirService,
    private toast: ToastService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.route.queryParamMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(p => {
      const tab = p.get('tab') as Tab | null;
      if (tab && ['klub', 'takmicari', 'turniri', 'prijavljeni', 'organizovani'].includes(tab)) {
        this.aktivniTab = tab;
        this.cdr.markForCheck();
      }
    });
    this.ucitajKlub();
    this.ucitajTakmicara();
    this.ucitajTurnire();
    this.ucitajPrijavljeneTurnire();
  }

  postaviTab(tab: Tab): void {
    this.router.navigate([], { queryParams: { tab }, queryParamsHandling: 'merge' });
    this.zatvoriSveForme();
  }

  private zatvoriSveForme(): void {
    this.prikaziFormTakmicara = false;
    this.takmicarZaUredjivanje = undefined;
    this.prikaziFormTurnira = false;
    this.turnirZaUredjivanje = undefined;
    this.rezimUredivanjaKluba = false;
  }

  ucitajKlub(): void {
    const id = this.auth.klubId();
    if (!id) return;
    this.ucitavanjeKluba = true;
    this.klubService.uzmiKlubPoId(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: k => {
        this.klub = k;
        this.napraviFormKluba(k);
        this.ucitavanjeKluba = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.ucitavanjeKluba = false;
        this.toast.show('Greška pri učitavanju podataka kluba.', 'error');
        this.cdr.markForCheck();
      }
    });
  }

  private napraviFormKluba(k: Klub): void {
    this.klubForm = this.fb.group({
      naziv: [k.naziv, [
        Validators.required,
        Validators.minLength(3),
        SrpskiValidatori.pocetnoVelikoSlovo()
      ]],
      grad: [k.grad, [
        Validators.required,
        SrpskiValidatori.pocetnoVelikoSlovo(),
        SrpskiValidatori.samoSlova()
      ]],
      drzava: [k.drzava, [
        Validators.required,
        SrpskiValidatori.pocetnoVelikoSlovo(),
        SrpskiValidatori.samoSlova()
      ]],
      adresa: [k.adresa, Validators.required],
      postanskiBroj: [k.postanskiBroj, [Validators.required, Validators.min(1000), Validators.max(99999)]],
      email: [k.email ?? '', [Validators.required, Validators.email]],
      brojTelefona: [k.brojTelefona, [Validators.required, balkanskiTelefon()]],
      trener: [k.trener ?? '', [SrpskiValidatori.pocetnoVelikoSlovo(), SrpskiValidatori.samoSlova()]]
    });
  }

  ukljuciUredivanjeKluba(): void {
    this.rezimUredivanjaKluba = !this.rezimUredivanjaKluba;
    this.greskaKluba = '';
    if (!this.rezimUredivanjaKluba && this.klub) this.napraviFormKluba(this.klub);
  }

  sacuvajKlub(): void {
    if (!this.klubForm.valid || !this.klub) { this.klubForm.markAllAsTouched(); return; }
    this.cuvanjeKluba = true;
    this.greskaKluba = '';
    const podaci: IKlub = { ...this.klubForm.value, id: this.klub.id, postanskiBroj: +this.klubForm.value.postanskiBroj };
    this.klubService.azurirajKlub(this.klub.id, podaci).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: azurirano => {
        this.klub = azurirano;
        this.rezimUredivanjaKluba = false;
        this.cuvanjeKluba = false;
        this.toast.show('Podaci kluba su uspešno sačuvani.', 'success');
        this.cdr.markForCheck();
      },
      error: () => {
        this.greskaKluba = 'Greška pri čuvanju. Pokušajte ponovo.';
        this.cuvanjeKluba = false;
        this.cdr.markForCheck();
      }
    });
  }

  /** Poruka o grešci za telefon kluba; prikazuje se već dok korisnik kuca. */
  porukaTelefona(): string | null {
    return porukaTelefona(this.klubForm?.get('brojTelefona') ?? null);
  }

  greskaPolja(polje: string): boolean {
    const c = this.klubForm?.get(polje);
    return !!(c?.invalid && c?.touched);
  }

  imaGreskaKluba(polje: string, tip: string): boolean {
    const c = this.klubForm?.get(polje);
    return !!(c?.touched && c?.hasError(tip));
  }

  ucitajTakmicara(): void {
    const id = this.auth.klubId();
    if (!id) return;
    this.ucitavanjeTakmicara = true;
    this.takmicarService.uzmiTakmicareZaKlub(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: t => { this.takmicari = t; this.ucitavanjeTakmicara = false; this.cdr.markForCheck(); },
      error: () => {
        this.ucitavanjeTakmicara = false;
        this.toast.show('Greška pri učitavanju takmičara.', 'error');
        this.cdr.markForCheck();
      }
    });
  }

  dodajTakmicara(): void {
    this.takmicarZaUredjivanje = undefined;
    this.prikaziFormTakmicara = true;
    this.greskaTakmicara = '';
  }

  urediTakmicara(t: Takmicar): void {
    this.takmicarZaUredjivanje = t;
    this.prikaziFormTakmicara = true;
    this.greskaTakmicara = '';
  }

  zatvoriModalTakmicara(): void {
    this.prikaziFormTakmicara = false;
    this.takmicarZaUredjivanje = undefined;
  }

  sacuvajTakmicara(podaci: ITakmicar): void {
    const jeUredjivanje = !!this.takmicarZaUredjivanje;
    this.cuvanjeTakmicara = true;
    this.greskaTakmicara = '';
    const obs = this.takmicarZaUredjivanje
      ? this.takmicarService.azurirajTakmicara(this.takmicarZaUredjivanje.id, podaci)
      : this.takmicarService.kreirajTakmicara(podaci);

    obs.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.cuvanjeTakmicara = false;
        this.toast.show(jeUredjivanje ? 'Takmičar je izmenjen.' : 'Takmičar je dodat.', 'success');
        this.ucitajTakmicara();
        // Uspešno sačuvano → zatvori popup
        this.zatvoriModalTakmicara();
        this.cdr.markForCheck();
      },
      error: () => {
        // Greška → popup ostaje otvoren, prikazuje se notifikacija
        this.greskaTakmicara = 'Greška pri čuvanju.';
        this.cuvanjeTakmicara = false;
        this.toast.show('Greška pri čuvanju takmičara.', 'error');
        this.cdr.markForCheck();
      }
    });
  }

  obrisiTakmicara(id: number): void {
    if (!confirm('Da li ste sigurni da želite da obrišete takmičara?')) return;
    this.brisanjeTakmicaraId = id;
    this.takmicarService.obrisiTakmicara(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.brisanjeTakmicaraId = null;
        this.toast.show('Takmičar je obrisan.', 'info');
        this.ucitajTakmicara();
        this.cdr.markForCheck();
      },
      error: () => { this.brisanjeTakmicaraId = null; this.greskaTakmicara = 'Greška pri brisanju.'; this.cdr.markForCheck(); }
    });
  }

  oznakaPojasa(p: string): string {
    const mapa: Record<string, string> = {
      beli: 'Beli', zuti: 'Žuti', narandzasti: 'Narandžasti',
      zeleni: 'Zeleni', plavi: 'Plavi', braon: 'Braon', crni: 'Crni'
    };
    return mapa[p] ?? p;
  }

  ucitajTurnire(): void {
    this.ucitavanjeTurnira = true;
    this.turnirService.getMojeTurnire().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: t => { this.turniri = t; this.ucitavanjeTurnira = false; this.cdr.markForCheck(); },
      error: () => {
        this.ucitavanjeTurnira = false;
        this.toast.show('Greška pri učitavanju turnira.', 'error');
        this.cdr.markForCheck();
      }
    });
  }

  dodajTurnir(): void {
    this.turnirZaUredjivanje = undefined;
    this.prikaziFormTurnira = true;
    this.greskaTurnira = '';
  }

  urediTurnir(t: Turnir): void {
    this.turnirZaUredjivanje = t;
    this.prikaziFormTurnira = true;
    this.greskaTurnira = '';
  }

  sacuvajTurnir(podaci: Partial<ITurnir>): void {
    const jeUredjivanje = !!this.turnirZaUredjivanje;
    this.cuvanjeTurnira = true;
    this.greskaTurnira = '';
    const obs = this.turnirZaUredjivanje
      ? this.turnirService.azurirajTurnir(this.turnirZaUredjivanje.id, podaci as ITurnir)
      : this.turnirService.kreirajTurnir(podaci as ITurnir);

    obs.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.prikaziFormTurnira = false;
        this.turnirZaUredjivanje = undefined;
        this.cuvanjeTurnira = false;
        this.toast.show(
          jeUredjivanje ? 'Zahtev je izmenjen.' : 'Zahtev je poslat i čeka odobrenje.',
          'success'
        );
        this.ucitajTurnire();
        this.cdr.markForCheck();
      },
      error: () => {
        this.greskaTurnira = 'Greška pri slanju zahteva. Pokušajte ponovo.';
        this.cuvanjeTurnira = false;
        this.cdr.markForCheck();
      }
    });
  }

  obrisiTurnir(id: number): void {
    if (!confirm('Da li ste sigurni da želite da obrišete ovaj zahtev?')) return;
    this.brisanjeTurniraId = id;
    this.turnirService.obrisiTurnir(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.brisanjeTurniraId = null;
        this.toast.show('Zahtev je obrisan.', 'info');
        this.ucitajTurnire();
        this.cdr.markForCheck();
      },
      error: () => { this.brisanjeTurniraId = null; this.greskaTurnira = 'Greška pri brisanju.'; this.cdr.markForCheck(); }
    });
  }

  ucitajPrijavljeneTurnire(): void {
    this.ucitavanjePrijavljenih = true;
    this.turnirService.getPrijavljeniTurniri().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: t => { this.prijavljeniTurniri = t; this.ucitavanjePrijavljenih = false; this.cdr.markForCheck(); },
      error: () => {
        this.ucitavanjePrijavljenih = false;
        this.toast.show('Greška pri učitavanju prijavljenih turnira.', 'error');
        this.cdr.markForCheck();
      }
    });
  }

  /** Status za badge (Turnir završen / U toku / Prijave od … / Prijave aktivne / Prijave zatvorene). */
  readonly prikazStatusa = prikazStatusaTurnira;

  vidljiviTakmicari(t: any): any[] {
    return t.mojiTakmicari?.slice(0, 5) ?? [];
  }

  brojDodatnihTakmicara(t: any): number {
    const ukupno = t.mojiTakmicari?.length ?? 0;
    return Math.max(0, ukupno - 5);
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

  oznakaStatusa(s: StatusTurnira): string {
    const mapa: Record<StatusTurnira, string> = {
      [StatusTurnira.NaCekanju]: 'Na čekanju',
      [StatusTurnira.Aktivan]: 'Odobreno',
      [StatusTurnira.Odbijen]: 'Odbijeno',
      [StatusTurnira.UToku]: 'U toku',
      [StatusTurnira.Zavrsen]: 'Završen'
    };
    return mapa[s] ?? s;
  }

  mozeDaUredi(t: Turnir): boolean {
    return t.status === StatusTurnira.NaCekanju;
  }
}
