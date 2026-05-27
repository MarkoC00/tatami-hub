import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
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

type Tab = 'klub' | 'takmicari' | 'turniri' | 'prijavljeni';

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
    TurnirFormComponent
  ],
  templateUrl: './moj-klub.component.html',
  styleUrl: './moj-klub.component.css'
})
export class MojKlubComponent implements OnInit {
  activeTab: Tab = 'klub';
  StatusTurnira = StatusTurnira;

  // Klub tab
  klub: Klub | null = null;
  klubLoading = false;
  klubSaving = false;
  klubEditMode = false;
  klubForm!: FormGroup;
  klubErrorMsg = '';

  // Takmicari tab
  takmicari: Takmicar[] = [];
  takmicariLoading = false;
  showTakmicarForm = false;
  editingTakmicar?: Takmicar;
  takmicarSaving = false;
  takmicarError = '';
  deletingTakmicarId: number | null = null;

  // Turniri tab
  turniri: Turnir[] = [];
  turniriLoading = false;
  showTurnirForm = false;
  editingTurnir?: Turnir;
  turnirSaving = false;
  turnirError = '';
  deletingTurnirId: number | null = null;

  // Prijavljeni turniri tab
  prijavljeniTurniri: any[] = [];
  prijavljeniLoading = false;

  constructor(
    public auth: AuthService,
    private fb: FormBuilder,
    private klubService: KlubService,
    private takmicarService: TakmicarService,
    private turnirService: TurnirService,
    private toast: ToastService
  ) {}

  ngOnInit(): void {
    this.loadKlub();
    this.loadTakmicari();
    this.loadTurniri();
    this.loadPrijavljeniTurniri();
  }

  // ── Tab switching ───────────────────────────────────────────────
  setTab(tab: Tab): void {
    this.activeTab = tab;
    this.closeAllForms();
  }

  private closeAllForms(): void {
    this.showTakmicarForm = false;
    this.editingTakmicar = undefined;
    this.showTurnirForm = false;
    this.editingTurnir = undefined;
    this.klubEditMode = false;
  }

  // ── Klub tab ────────────────────────────────────────────────────
  loadKlub(): void {
    const id = this.auth.klubId();
    if (!id) return;
    this.klubLoading = true;
    this.klubService.getKlubById(id).subscribe({
      next: k => {
        this.klub = k;
        this.buildKlubForm(k);
        this.klubLoading = false;
      },
      error: () => {
        this.klubLoading = false;
        this.toast.show('Greška pri učitavanju podataka kluba.', 'error');
      }
    });
  }

  private buildKlubForm(k: Klub): void {
    this.klubForm = this.fb.group({
      naziv: [k.naziv, Validators.required],
      grad: [k.grad, Validators.required],
      drzava: [k.drzava, Validators.required],
      adresa: [k.adresa, Validators.required],
      postanskiBroj: [k.postanskiBroj, [Validators.required, Validators.min(1)]],
      email: [k.email ?? '', Validators.email],
      brojTelefona: [k.brojTelefona, Validators.required],
      trener: [k.trener ?? '']
    });
  }

  toggleKlubEdit(): void {
    this.klubEditMode = !this.klubEditMode;
    this.klubErrorMsg = '';
    if (!this.klubEditMode && this.klub) this.buildKlubForm(this.klub);
  }

  saveKlub(): void {
    if (!this.klubForm.valid || !this.klub) { this.klubForm.markAllAsTouched(); return; }
    this.klubSaving = true;
    this.klubErrorMsg = '';
    const data: IKlub = { ...this.klubForm.value, id: this.klub.id, postanskiBroj: +this.klubForm.value.postanskiBroj };
    this.klubService.updateKlub(this.klub.id, data).subscribe({
      next: updated => {
        this.klub = updated;
        this.klubEditMode = false;
        this.klubSaving = false;
        this.toast.show('Podaci kluba su uspešno sačuvani.', 'success');
      },
      error: () => {
        this.klubErrorMsg = 'Greška pri čuvanju. Pokušajte ponovo.';
        this.klubSaving = false;
      }
    });
  }

  klubErr(field: string): boolean {
    const c = this.klubForm?.get(field);
    return !!(c?.invalid && c?.touched);
  }

  // ── Takmičari tab ───────────────────────────────────────────────
  loadTakmicari(): void {
    const id = this.auth.klubId();
    if (!id) return;
    this.takmicariLoading = true;
    this.takmicarService.getTakmicarByKlubId(id).subscribe({
      next: t => { this.takmicari = t; this.takmicariLoading = false; },
      error: () => {
        this.takmicariLoading = false;
        this.toast.show('Greška pri učitavanju takmičara.', 'error');
      }
    });
  }

  openAddTakmicar(): void {
    this.editingTakmicar = undefined;
    this.showTakmicarForm = true;
    this.takmicarError = '';
  }

  openEditTakmicar(t: Takmicar): void {
    this.editingTakmicar = t;
    this.showTakmicarForm = true;
    this.takmicarError = '';
  }

  saveTakmicar(data: ITakmicar): void {
    const isEdit = !!this.editingTakmicar;
    this.takmicarSaving = true;
    this.takmicarError = '';
    const obs = this.editingTakmicar
      ? this.takmicarService.updateTakmicar(this.editingTakmicar.id, data)
      : this.takmicarService.createTakmicar(data);

    obs.subscribe({
      next: () => {
        this.showTakmicarForm = false;
        this.editingTakmicar = undefined;
        this.takmicarSaving = false;
        this.toast.show(isEdit ? 'Takmičar je izmenjen.' : 'Takmičar je dodat.', 'success');
        this.loadTakmicari();
      },
      error: () => {
        this.takmicarError = 'Greška pri čuvanju.';
        this.takmicarSaving = false;
      }
    });
  }

  deleteTakmicar(id: number): void {
    if (!confirm('Da li ste sigurni da želite da obrišete takmičara?')) return;
    this.deletingTakmicarId = id;
    this.takmicarService.deleteTakmicar(id).subscribe({
      next: () => {
        this.deletingTakmicarId = null;
        this.toast.show('Takmičar je obrisan.', 'info');
        this.loadTakmicari();
      },
      error: () => { this.deletingTakmicarId = null; this.takmicarError = 'Greška pri brisanju.'; }
    });
  }

  pojasLabel(p: string): string {
    const map: Record<string, string> = {
      beli: 'Beli', zuti: 'Žuti', narandast: 'Narandžasti',
      zeleni: 'Zeleni', plavi: 'Plavi', braon: 'Braon', crni: 'Crni'
    };
    return map[p] ?? p;
  }

  // ── Turniri tab ─────────────────────────────────────────────────
  loadTurniri(): void {
    this.turniriLoading = true;
    this.turnirService.getMojeTurnire().subscribe({
      next: t => { this.turniri = t; this.turniriLoading = false; },
      error: () => {
        this.turniriLoading = false;
        this.toast.show('Greška pri učitavanju turnira.', 'error');
      }
    });
  }

  openAddTurnir(): void {
    this.editingTurnir = undefined;
    this.showTurnirForm = true;
    this.turnirError = '';
  }

  openEditTurnir(t: Turnir): void {
    this.editingTurnir = t;
    this.showTurnirForm = true;
    this.turnirError = '';
  }

  saveTurnir(data: Partial<ITurnir>): void {
    const isEdit = !!this.editingTurnir;
    this.turnirSaving = true;
    this.turnirError = '';
    const obs = this.editingTurnir
      ? this.turnirService.updateTurnir(this.editingTurnir.id, data as ITurnir)
      : this.turnirService.createTurnir(data as ITurnir);

    obs.subscribe({
      next: () => {
        this.showTurnirForm = false;
        this.editingTurnir = undefined;
        this.turnirSaving = false;
        this.toast.show(
          isEdit ? 'Zahtev je izmenjen.' : 'Zahtev je poslat i čeka odobrenje.',
          'success'
        );
        this.loadTurniri();
      },
      error: () => {
        this.turnirError = 'Greška pri slanju zahteva. Pokušajte ponovo.';
        this.turnirSaving = false;
      }
    });
  }

  deleteTurnir(id: number): void {
    if (!confirm('Da li ste sigurni da želite da obrišete ovaj zahtev?')) return;
    this.deletingTurnirId = id;
    this.turnirService.deleteTurnir(id).subscribe({
      next: () => {
        this.deletingTurnirId = null;
        this.toast.show('Zahtev je obrisan.', 'info');
        this.loadTurniri();
      },
      error: () => { this.deletingTurnirId = null; this.turnirError = 'Greška pri brisanju.'; }
    });
  }

  loadPrijavljeniTurniri(): void {
    this.prijavljeniLoading = true;
    this.turnirService.getPrijavljeniTurniri().subscribe({
      next: t => { this.prijavljeniTurniri = t; this.prijavljeniLoading = false; },
      error: () => {
        this.prijavljeniLoading = false;
        this.toast.show('Greška pri učitavanju prijavljenih turnira.', 'error');
      }
    });
  }

  getTournamentStatus(turnir: { datumZavrsetkaPrijave: string | Date }): string {
    const now = new Date();
    const kraj = new Date(turnir.datumZavrsetkaPrijave as string);
    return kraj > now ? 'Prijave otvorene' : 'Prijave zatvorene';
  }

  visibleTakmicari(t: any): any[] {
    return t.mojiTakmicari?.slice(0, 5) ?? [];
  }

  extraTakmicariCount(t: any): number {
    const total = t.mojiTakmicari?.length ?? 0;
    return Math.max(0, total - 5);
  }

  tipPrijaveLabel(tip: string): string {
    const map: Record<string, string> = {
      PojedinacneKate: 'Ind. Kate',
      PojedinacneBorbe: 'Ind. Borbe',
      EkipnoKate: 'Ekip. Kate',
      EkipnoBorbe: 'Ekip. Borbe'
    };
    return map[tip] ?? tip;
  }

  statusLabel(s: StatusTurnira): string {
    const map: Record<StatusTurnira, string> = {
      [StatusTurnira.NaCekanju]: 'Na čekanju',
      [StatusTurnira.Aktivan]: 'Odobreno',
      [StatusTurnira.Odbijen]: 'Odbijeno'
    };
    return map[s] ?? s;
  }

  canEdit(t: Turnir): boolean {
    return t.status === StatusTurnira.NaCekanju;
  }
}
